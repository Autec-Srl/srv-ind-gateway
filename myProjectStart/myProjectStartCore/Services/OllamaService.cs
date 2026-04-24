using System.Net.Http.Json;
using System.Text.Json;
using myProjectStartCore.AppsCore;

namespace myProjectStartCore.Services
{
    public class OllamaService
    {
        private readonly HttpClient _httpClient;

        public OllamaService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        private static string GetBaseUrl()
        {
            var url = CodeUtil.AppSettingsGetValue("OLLAMAURL");
            return string.IsNullOrWhiteSpace(url) ? "" : url.TrimEnd('/') + "/";
        }

        public async Task<List<string>> ListModelsAsync(CancellationToken cancellationToken = default)
        {
            var baseUrl = GetBaseUrl();
            if (string.IsNullOrEmpty(baseUrl)) return new List<string>();

            try
            {
                var response = await _httpClient.GetAsync(baseUrl + "api/tags", cancellationToken);
                if (!response.IsSuccessStatusCode) return new List<string>();

                var json = await response.Content.ReadAsStringAsync(cancellationToken);
                var doc = JsonDocument.Parse(json);
                var list = new List<string>();
                if (doc.RootElement.TryGetProperty("models", out var models) && models.ValueKind == JsonValueKind.Array)
                {
                    foreach (var m in models.EnumerateArray())
                    {
                        if (m.TryGetProperty("name", out var name))
                            list.Add(name.GetString() ?? "");
                    }
                }
                return list;
            }
            catch
            {
                return new List<string>();
            }
        }

        public async Task<string?> GenerateAsync(string modelName, string prompt, CancellationToken cancellationToken = default)
        {
            var baseUrl = GetBaseUrl();
            if (string.IsNullOrEmpty(baseUrl) || string.IsNullOrWhiteSpace(modelName)) return null;

            try
            {
                var body = new { model = modelName, prompt, stream = false };
                var response = await _httpClient.PostAsJsonAsync(baseUrl + "api/generate", body, cancellationToken);
                if (!response.IsSuccessStatusCode) return null;

                var json = await response.Content.ReadAsStringAsync(cancellationToken);
                var doc = JsonDocument.Parse(json);
                if (doc.RootElement.TryGetProperty("response", out var responseEl))
                    return responseEl.GetString()?.Trim();
                return null;
            }
            catch
            {
                return null;
            }
        }
    }
}
