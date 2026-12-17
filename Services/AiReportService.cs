using System.Text;
using System.Text.Json;

namespace WebApplication1.Services
{
    public class AiReportService
    {
        private readonly HttpClient _httpClient;

        public AiReportService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<string> GenerateSummary(string prompt)
        {
            // ── Ollama runs locally on your machine ───────
            // No API key needed — completely free
            var url = "http://localhost:11434/api/generate";

            // ── Build request body ────────────────────────
            var requestBody = new
            {
                model = "llama3.2",   // model you pulled with: ollama pull llama3.2
                prompt = prompt,
                stream = false          // wait for full response, not streaming
            };

            var json = JsonSerializer.Serialize(requestBody);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            // ── Send request to Ollama ────────────────────
            HttpResponseMessage response;
            try
            {
                response = await _httpClient.PostAsync(url, content);
            }
            catch (HttpRequestException)
            {
                // Ollama is not running
                return "Ollama is not running. Please start it by running: ollama serve";
            }

            var responseJson = await response.Content.ReadAsStringAsync();

            // ── Check for errors ──────────────────────────
            if (!response.IsSuccessStatusCode)
            {
                try
                {
                    using var errDoc = JsonDocument.Parse(responseJson);
                    var errMsg = errDoc.RootElement
                        .GetProperty("error")
                        .GetString();
                    return $"Ollama Error: {errMsg}";
                }
                catch
                {
                    return $"Ollama Error ({response.StatusCode}): {responseJson}";
                }
            }

            // ── Parse successful response ─────────────────
            try
            {
                using var doc = JsonDocument.Parse(responseJson);
                var text = doc.RootElement
                    .GetProperty("response")
                    .GetString();

                return text ?? "No response from Ollama.";
            }
            catch (Exception ex)
            {
                return $"Failed to parse response: {ex.Message}\n\nRaw: {responseJson}";
            }
        }
    }
}