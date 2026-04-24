using Microsoft.AspNetCore.Mvc;
using myProjectStartCore.AppsCore;
using myProjectStartCore.ViewModels;
using System.Text.Json;

namespace myProjectStartCore.Controllers
{
    [CodeAuthorize(Role.ADMIN)]
    public class DbManagerController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _config;
        private readonly ILogger<DbManagerController> _logger;

        public DbManagerController(IHttpClientFactory httpClientFactory, IConfiguration config, ILogger<DbManagerController> logger)
        {
            _httpClientFactory = httpClientFactory;
            _config = config;
            _logger = logger;
        }

        private string FlaskBaseUrl => _config["DbManager:BaseUrl"] ?? "http://localhost:5007";

        public async Task<IActionResult> Index()
        {
            var model = new DbManagerViewModel();

            try
            {
                var client = _httpClientFactory.CreateClient("DbManager");
                var response = await client.GetAsync($"{FlaskBaseUrl}/");

                if (response.IsSuccessStatusCode)
                {
                    var html = await response.Content.ReadAsStringAsync();
                    // Extract table names from the Flask response
                    model.Tables = ExtractTableNames(html);
                }
                else
                {
                    model.Error = $"Flask server returned {response.StatusCode}. Is db_manager running on {FlaskBaseUrl}?";
                }
            }
            catch (HttpRequestException ex)
            {
                _logger.LogWarning(ex, "Cannot connect to Flask db_manager at {Url}", FlaskBaseUrl);
                model.Error = $"Cannot connect to Flask db_manager at {FlaskBaseUrl}. Start it with: python src/main_server.py";
            }

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> GetFields(string table)
        {
            try
            {
                var client = _httpClientFactory.CreateClient("DbManager");
                var response = await client.GetAsync($"{FlaskBaseUrl}/get_table_fields?table={Uri.EscapeDataString(table)}");
                var json = await response.Content.ReadAsStringAsync();
                return Content(json, "application/json");
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Error getting fields for table {Table}", table);
                return Json(new { fields = Array.Empty<string>(), error = ex.Message });
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> BuildUrl(string table, int record, string? field, string? value)
        {
            try
            {
                var client = _httpClientFactory.CreateClient("DbManager");
                var payload = new { table, record, field = field ?? "", value = value ?? "" };
                var content = new StringContent(JsonSerializer.Serialize(payload), System.Text.Encoding.UTF8, "application/json");
                var response = await client.PostAsync($"{FlaskBaseUrl}/build_api_url", content);
                var json = await response.Content.ReadAsStringAsync();
                return Content(json, "application/json");
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Error building URL");
                return Json(new { error = ex.Message });
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Query(string encryptedUrl)
        {
            try
            {
                // Token is URL-safe base64 — pass raw, no re-encoding
                var client = _httpClientFactory.CreateClient("DbManager");
                var response = await client.GetAsync($"{FlaskBaseUrl}/api/query?q={encryptedUrl}");
                var json = await response.Content.ReadAsStringAsync();
                return Content(json, "application/json");
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Error querying db_manager");
                return Json(new { error = ex.Message });
            }
        }

        private static List<string> ExtractTableNames(string html)
        {
            var tables = new List<string>();
            // Flask renders: <li data-value="TableName">TableName</li>
            var regex = new System.Text.RegularExpressions.Regex(@"data-value=""([^""]+)""", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
            foreach (System.Text.RegularExpressions.Match match in regex.Matches(html))
            {
                var val = match.Groups[1].Value;
                if (!string.IsNullOrEmpty(val))
                    tables.Add(val);
            }
            return tables.Distinct().OrderBy(t => t).ToList();
        }
    }
}
