using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authentication.Negotiate;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using myProjectStartCore.AppsCore;
using myProjectStartCore.Data;
using myProjectStartCore.Services;
using NLog;
using NLog.Web;
using Scalar.AspNetCore;
using System.Net;
using System.Text;
using System.Threading.RateLimiting;

var logger = LogManager.Setup().LoadConfigurationFromAppSettings().GetCurrentClassLogger();
logger.Debug("Application starting...");

try
{
    var builder = WebApplication.CreateBuilder(args);

    // NLog
    builder.Logging.ClearProviders();
    builder.Host.UseNLog();

    // DbContext — SQLite in Development, SQL Server in Production
    if (builder.Environment.IsDevelopment())
    {
        var dbPath = Path.Combine(builder.Environment.ContentRootPath, "AppData", "autec.db");
        builder.Services.AddDbContext<AppDbContext>(options =>
            options.UseSqlite($"Data Source={dbPath}"));
    }
    else
    {
        builder.Services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(builder.Configuration.GetConnectionString("DbContext")));
    }

    // In-memory cache (used for user images, etc.)
    builder.Services.AddMemoryCache();
    builder.Services.AddResponseCaching();

    // Session
    builder.Services.AddDistributedMemoryCache();
    builder.Services.AddSession(options =>
    {
        options.IdleTimeout = TimeSpan.FromMinutes(480);
        options.Cookie.HttpOnly = true;
        options.Cookie.IsEssential = true;
        options.Cookie.Name = ".myProjectStartCore.Session";
    });

    // HttpContextAccessor
    builder.Services.AddHttpContextAccessor();

    // JWT Authentication
    var jwtKey = builder.Configuration["Jwt:Key"]!;
    var jwtIssuer = builder.Configuration["Jwt:Issuer"]!;
    var jwtAudience = builder.Configuration["Jwt:Audience"]!;

    builder.Services.AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtIssuer,
            ValidAudience = jwtAudience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
        };
        // Read JWT from cookie for MVC views
        options.Events = new JwtBearerEvents
        {
            OnMessageReceived = context =>
            {
                if (context.Request.Cookies.ContainsKey("JwtToken"))
                {
                    context.Token = context.Request.Cookies["JwtToken"];
                }
                return Task.CompletedTask;
            }
        };
    })
    .AddNegotiate(); // Windows Authentication for login endpoint

    builder.Services.AddAuthorization();

    // Forwarded Headers — resolve real client IP when behind a reverse proxy.
    // TrustedProxies must be set in appsettings to the proxy's IP(s); only headers
    // from those IPs are trusted, preventing X-Forwarded-For spoofing.
    builder.Services.Configure<ForwardedHeadersOptions>(options =>
    {
        options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
        var trustedProxies = builder.Configuration
            .GetSection("ReverseProxy:TrustedProxies")
            .Get<string[]>() ?? [];
        foreach (var proxy in trustedProxies)
        {
            if (IPAddress.TryParse(proxy, out var ip))
                options.KnownProxies.Add(ip);
        }
    });

    // Rate Limiting — brute-force protection on the login endpoint (per client IP)
    builder.Services.AddRateLimiter(options =>
    {
        options.AddPolicy("login", httpContext =>
            RateLimitPartition.GetFixedWindowLimiter(
                partitionKey: httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                factory: _ => new FixedWindowRateLimiterOptions
                {
                    PermitLimit = 10,
                    Window = TimeSpan.FromMinutes(2),
                    QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                    QueueLimit = 0
                }));

        options.OnRejected = (context, _) =>
        {
            context.HttpContext.Response.Redirect("/Auth/Login?rateLimited=true");
            return ValueTask.CompletedTask;
        };
    });

    // Services
    builder.Services.AddScoped<IJwtTokenService, JwtTokenService>();
    builder.Services.AddScoped<IAppDocumentService, AppDocumentService>();
    builder.Services.AddHttpClient<OllamaService>();

    // HttpClientFactory for DbManager (Flask proxy)
    builder.Services.AddHttpClient("DbManager");

    // Auto-start Flask db_manager process with the .NET app
    builder.Services.AddSingleton<FlaskManagerService>();
    builder.Services.AddSingleton<IFlaskManagerService>(sp => sp.GetRequiredService<FlaskManagerService>());
    builder.Services.AddHostedService(sp => sp.GetRequiredService<FlaskManagerService>());

    // Health Checks
    builder.Services.AddHealthChecks()
        .AddDbContextCheck<AppDbContext>();

    // MVC
    builder.Services.AddControllersWithViews();

    // OpenAPI — Development only (UI at /scalar/v1)
    if (builder.Environment.IsDevelopment())
        builder.Services.AddOpenApi();

    var app = builder.Build();

    // Initialize SQLite database in Development (creates DB and seeds from demodata.sql if missing)
    if (app.Environment.IsDevelopment())
    {
        using var scope = app.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        DbInitializer.Initialize(db, app.Environment.ContentRootPath);
    }

    // Configure static accessor for MySession and CodeUtil
    var httpContextAccessor = app.Services.GetRequiredService<IHttpContextAccessor>();
    MySession.Configure(httpContextAccessor);
    CodeUtil.Configure(app.Services);

    // Configure the HTTP request pipeline
    if (!app.Environment.IsDevelopment())
    {
        app.UseExceptionHandler("/Home/Error");
        app.UseHsts();
    }

    app.UseForwardedHeaders();
    app.UseHttpsRedirection();

    // Security headers — applied before static files so every response is covered.
    // 'unsafe-inline' in script-src/style-src is required because the layout uses
    // inline <script> blocks (theme toggle, DataTables, modals) and document.write()
    // for inline styles.  To harden further, replace with per-request CSP nonces.
    // /scalar/* paths (Development only) need cdn.jsdelivr.net for the Scalar UI bundle.
    app.Use(async (context, next) =>
    {
        var path    = context.Request.Path.Value ?? "";
        var isScalar = path.StartsWith("/scalar", StringComparison.OrdinalIgnoreCase);
        var isFlask  = path.StartsWith("/FlaskManager", StringComparison.OrdinalIgnoreCase);

        var headers = context.Response.Headers;
        headers["X-Frame-Options"]        = "DENY";
        headers["X-Content-Type-Options"] = "nosniff";
        headers["Referrer-Policy"]        = "strict-origin-when-cross-origin";
        headers["Permissions-Policy"]     = "camera=(), microphone=(), geolocation=(), payment=(), usb=()";

        var flaskUrl = builder.Configuration["DbManager:PublicUrl"] ?? builder.Configuration["DbManager:BaseUrl"] ?? "";
        var frameSrc = isFlask && !string.IsNullOrEmpty(flaskUrl)
            ? $"frame-src {flaskUrl}; "
            : "";

        headers["Content-Security-Policy"] =
            "default-src 'self'; " +
            (isScalar
                ? "script-src 'self' 'unsafe-inline' https://cdn.jsdelivr.net; "
                + "style-src 'self' 'unsafe-inline' https://cdn.jsdelivr.net https://fonts.googleapis.com; "
                + "font-src 'self' https://fonts.gstatic.com; "
                : "script-src 'self' 'unsafe-inline'; "
                + "style-src 'self' 'unsafe-inline'; "
                + "font-src 'self'; ") +
            "img-src 'self' data:; " +
            "connect-src 'self'; " +
            frameSrc +
            "object-src 'none'; " +
            "base-uri 'self'; " +
            "form-action 'self'; " +
            "frame-ancestors 'none'";
        await next();
    });

    app.UseStaticFiles();
    app.UseResponseCaching();
    app.UseRouting();
    app.UseRateLimiter();

    // Strip Negotiate Authorization header from non-WindowsLogin requests.
    // Prevents Negotiate tokens from leaking into normal JWT-authenticated requests.
    app.Use(async (context, next) =>
    {
        var path = context.Request.Path.Value ?? "";
        if (!path.Equals("/Auth/WindowsLogin", StringComparison.OrdinalIgnoreCase))
        {
            var authHeader = context.Request.Headers.Authorization.ToString();
            if (authHeader.StartsWith("Negotiate", StringComparison.OrdinalIgnoreCase) ||
                authHeader.StartsWith("NTLM", StringComparison.OrdinalIgnoreCase))
            {
                context.Request.Headers.Remove("Authorization");
            }
        }
        await next();
    });

    app.UseAuthentication();
    app.UseAuthorization();
    app.UseSession();

    // Session recovery: if user is JWT-authenticated but session has no roles,
    // rebuild session from JWT claims (handles app restarts, session expiry, etc.).
    // Uses claims only -- no DB/EF Core -- to avoid model-building deadlocks
    // and Negotiate connection corruption issues.
    app.Use(async (context, next) =>
    {
        if (context.User?.Identity?.IsAuthenticated == true
            && string.IsNullOrEmpty(context.Session.GetString("Roles")))
        {
            var claims = context.User.Claims;
            var userId = context.User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            var completeName = context.User.FindFirst(System.Security.Claims.ClaimTypes.Name)?.Value ?? "";
            var roles = claims
                .Where(c => c.Type == System.Security.Claims.ClaimTypes.Role)
                .Select(c => c.Value)
                .ToList();

            if (!string.IsNullOrEmpty(userId) && roles.Count > 0)
            {
                var session = context.Session;
                session.SetString("Roles", System.Text.Json.JsonSerializer.Serialize(roles));
                session.SetString("Username", userId);
                session.SetString("CompleteName", completeName);
                session.SetString("WindowsAuthentication", userId.Contains("\\") ? "1" : "0");
                session.SetString("Language", "EN");
                session.SetString("DateFormat", "dd/MM/yyyy");
                session.SetString("NumberDecimalSeparator", ",");
                session.SetString("NumberGroupSeparator", ".");
            }
        }
        await next();
    });

    app.MapHealthChecks("/health");

    // OpenAPI document + Scalar UI — Development only
    if (app.Environment.IsDevelopment())
    {
        app.MapOpenApi(); // /openapi/v1.json
        app.MapScalarApiReference(options =>
        {
            options
                .WithTitle("myProjectStartCore API")
                .WithDefaultHttpClient(ScalarTarget.CSharp, ScalarClient.HttpClient);
        });
    }

    app.MapControllerRoute(
        name: "default",
        pattern: "{controller=Home}/{action=Index}/{id?}");

    app.Run();
}
catch (Exception ex)
{
    logger.Error(ex, "Application stopped due to exception");
    throw;
}
finally
{
    LogManager.Shutdown();
}
