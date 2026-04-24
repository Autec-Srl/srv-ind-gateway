namespace myProjectStartCore.Services
{
    public interface IFlaskManagerService
    {
        bool IsRunning { get; }
        int? Pid { get; }
        DateTime? StartedAt { get; }
        IReadOnlyList<string> RecentLogs { get; }
        Task RestartAsync();
    }

    /// <summary>
    /// Hosted service that starts the Flask db_manager Python process
    /// when the .NET app starts, and kills it when the app stops.
    /// Configure path and command in appsettings: DbManager:PythonExe, DbManager:ScriptPath
    /// </summary>
    public class FlaskManagerService : BackgroundService, IFlaskManagerService
    {
        private readonly IConfiguration _config;
        private readonly ILogger<FlaskManagerService> _logger;
        private System.Diagnostics.Process? _process;
        private readonly object _lock = new();
        private readonly Queue<string> _logBuffer = new();
        private const int MaxLogLines = 200;

        public bool IsRunning
        {
            get
            {
                lock (_lock)
                    return _process != null && !_process.HasExited;
            }
        }
        public int? Pid
        {
            get
            {
                lock (_lock)
                    return (_process != null && !_process.HasExited) ? _process.Id : null;
            }
        }
        public DateTime? StartedAt { get; private set; }
        public IReadOnlyList<string> RecentLogs
        {
            get { lock (_lock) return _logBuffer.ToList(); }
        }

        public FlaskManagerService(IConfiguration config, ILogger<FlaskManagerService> logger)
        {
            _config = config;
            _logger = logger;
        }

        private void AppendLog(string line)
        {
            lock (_lock)
            {
                if (_logBuffer.Count >= MaxLogLines)
                    _logBuffer.Dequeue();
                _logBuffer.Enqueue($"{DateTime.Now:HH:mm:ss} {line}");
            }
        }

        private bool StartProcess()
        {
            var pythonExe  = _config["DbManager:PythonExe"];
            var scriptPath = _config["DbManager:ScriptPath"];

            if (string.IsNullOrEmpty(pythonExe) || string.IsNullOrEmpty(scriptPath))
            {
                _logger.LogInformation("FlaskManagerService: DbManager:PythonExe or DbManager:ScriptPath not configured, skipping auto-start.");
                return false;
            }
            if (!File.Exists(pythonExe))
            {
                _logger.LogWarning("FlaskManagerService: Python executable not found at {Path}", pythonExe);
                return false;
            }
            if (!File.Exists(scriptPath))
            {
                _logger.LogWarning("FlaskManagerService: Flask script not found at {Path}", scriptPath);
                return false;
            }

            var startInfo = new System.Diagnostics.ProcessStartInfo
            {
                FileName = pythonExe,
                Arguments = scriptPath,
                WorkingDirectory = Path.GetDirectoryName(scriptPath),
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true
            };

            var proc = new System.Diagnostics.Process { StartInfo = startInfo };

            proc.OutputDataReceived += (_, e) =>
            {
                if (!string.IsNullOrEmpty(e.Data))
                {
                    _logger.LogInformation("[Flask] {Line}", e.Data);
                    AppendLog(e.Data);
                }
            };
            proc.ErrorDataReceived += (_, e) =>
            {
                if (!string.IsNullOrEmpty(e.Data))
                {
                    _logger.LogInformation("[Flask/stderr] {Line}", e.Data);
                    AppendLog(e.Data);
                }
            };

            proc.Start();
            proc.BeginOutputReadLine();
            proc.BeginErrorReadLine();

            lock (_lock) { _process = proc; }
            StartedAt = DateTime.Now;

            _logger.LogInformation("FlaskManagerService: Started Flask process PID={Pid}", proc.Id);
            AppendLog($"[SYS] Process started PID={proc.Id}");
            return true;
        }

        private void KillProcess()
        {
            lock (_lock)
            {
                try
                {
                    if (_process != null && !_process.HasExited)
                    {
                        _logger.LogInformation("FlaskManagerService: Killing Flask process PID={Pid}", _process.Id);
                        AppendLog($"[SYS] Process killed PID={_process.Id}");
                        _process.Kill(entireProcessTree: true);
                    }
                }
                catch (InvalidOperationException) { }
                _process?.Dispose();
                _process = null;
            }
            StartedAt = null;
        }

        public Task RestartAsync()
        {
            KillProcess();
            StartProcess();
            return Task.CompletedTask;
        }

        protected override Task ExecuteAsync(CancellationToken stoppingToken)
        {
            StartProcess();

            stoppingToken.Register(KillProcess);

            return Task.CompletedTask;
        }

        public override void Dispose()
        {
            KillProcess();
            base.Dispose();
        }
    }
}
