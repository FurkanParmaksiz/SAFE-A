using System.Net.Http.Json;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace SafeA.Services
{
    public class ChatMessage
    {
        [JsonPropertyName("role")] public string Role { get; set; }
        [JsonPropertyName("content")] public string Content { get; set; }
    }

    public class OllamaClient
    {
        public const string BaseUrl = "http://localhost:11434";
        public const string ModelName = "gemma2:9b";

        private static readonly HttpClient http = new HttpClient
        {
            BaseAddress = new Uri(BaseUrl),
            Timeout = TimeSpan.FromMinutes(3)
        };

        private class OllamaOptions
        {
            [JsonPropertyName("temperature")] public double Temperature { get; set; } = 0.2;
            [JsonPropertyName("repeat_penalty")] public double RepeatPenalty { get; set; } = 1.15;
            [JsonPropertyName("num_ctx")] public int NumCtx { get; set; } = 1024;
            [JsonPropertyName("num_predict")] public int NumPredict { get; set; } = 700;
        }

        private class ChatRequest
        {
            [JsonPropertyName("model")] public string Model { get; set; }
            [JsonPropertyName("messages")] public List<ChatMessage> Messages { get; set; }
            [JsonPropertyName("stream")] public bool Stream { get; set; }
            [JsonPropertyName("keep_alive")] public string KeepAlive { get; set; } = "30m";
            [JsonPropertyName("options")] public OllamaOptions Options { get; set; } = new OllamaOptions();
        }

        private class ChatResponse
        {
            [JsonPropertyName("message")] public ChatMessage Message { get; set; }
            [JsonPropertyName("done")] public bool Done { get; set; }
        }

        public async IAsyncEnumerable<string> StreamAsync(
            List<ChatMessage> messages,
            [EnumeratorCancellation] CancellationToken token = default)
        {
            var request = new ChatRequest { Model = ModelName, Messages = messages, Stream = true };

            using var reqMsg = new HttpRequestMessage(HttpMethod.Post, "/api/chat")
            {
                Content = JsonContent.Create(request)
            };

            using var response = await http.SendAsync(reqMsg, HttpCompletionOption.ResponseHeadersRead, token);
            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                throw new InvalidOperationException(
                    $"'{ModelName}' modeli bulunamadı. Komut satırında 'ollama pull {ModelName}' çalıştırın.");

            response.EnsureSuccessStatusCode();

            using var stream = await response.Content.ReadAsStreamAsync(token);
            using var reader = new StreamReader(stream);

            while (!reader.EndOfStream && !token.IsCancellationRequested)
            {
                string line = await reader.ReadLineAsync(token);
                if (string.IsNullOrWhiteSpace(line)) continue;

                var chunk = JsonSerializer.Deserialize<ChatResponse>(line);
                string piece = chunk?.Message?.Content ?? "";
                if (piece.Length > 0) yield return piece;

                if (chunk?.Done == true) break;
            }
        }

        public async Task<string> SendAsync(List<ChatMessage> messages, CancellationToken token)
        {
            var request = new ChatRequest { Model = ModelName, Messages = messages, Stream = false };

            using (HttpResponseMessage response = await http.PostAsJsonAsync("/api/chat", request, token))
            {
                if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                    throw new InvalidOperationException(
                        $"'{ModelName}' modeli bulunamadı. Komut satırında 'ollama pull {ModelName}' çalıştırın.");

                response.EnsureSuccessStatusCode();
                ChatResponse result = await response.Content.ReadFromJsonAsync<ChatResponse>(cancellationToken: token);
                return result?.Message?.Content?.Trim() ?? "";
            }
        }

        public async Task<string> AskSingleAsync(string systemPrompt, string userPrompt, CancellationToken token = default)
        {
            var messages = new List<ChatMessage>
            {
                new ChatMessage { Role = "system", Content = systemPrompt },
                new ChatMessage { Role = "user", Content = userPrompt }
            };
            return await SendAsync(messages, token);
        }
    }
}