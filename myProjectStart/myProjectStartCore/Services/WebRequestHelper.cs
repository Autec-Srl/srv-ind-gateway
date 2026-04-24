using System.Text.Json;

namespace myProjectStartCore.Services
{
    public static class WebRequestHelper
    {
        private static readonly HttpClient _httpClient = new HttpClient(new HttpClientHandler
        {
            UseDefaultCredentials = true
        })
        {
            Timeout = TimeSpan.FromSeconds(3)
        };

        public static T? MakeRequest<T>(string url)
        {
            try
            {
                var response = _httpClient.GetAsync(url).Result;
                if (response.IsSuccessStatusCode)
                {
                    var json = response.Content.ReadAsStringAsync().Result;
                    return JsonSerializer.Deserialize<T>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                }
            }
            catch { }
            return default;
        }

        /// <summary>
        /// Gets raw bytes and content type from a URL (e.g. for proxying images). Uses DefaultCredentials.
        /// </summary>
        public static (byte[]? Bytes, string? ContentType) GetBytes(string url)
        {
            try
            {
                var response = _httpClient.GetAsync(url).Result;
                if (response.IsSuccessStatusCode)
                {
                    var bytes = response.Content.ReadAsByteArrayAsync().Result;
                    var contentType = response.Content.Headers.ContentType?.ToString() ?? "application/octet-stream";
                    return (bytes, contentType);
                }
            }
            catch { }
            return (null, null);
        }
    }
}
