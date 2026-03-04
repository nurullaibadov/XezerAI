using Newtonsoft.Json;
using System.Text;
using XezerAI.Data;

namespace XezerAI.Services
{
    public class AiService
    {
        private readonly IConfiguration _config;
        private readonly AppDbContext _db;
        private readonly HttpClient _httpClient;

        public AiService(IConfiguration config, AppDbContext db, IHttpClientFactory httpClientFactory)
        {
            _config = config;
            _db = db;
            _httpClient = httpClientFactory.CreateClient();
            _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {_config["OpenAI:ApiKey"]}");
        }

        public async Task<string> GetSystemPromptAsync()
        {
            var prompt = _db.SystemPrompts.FirstOrDefault(p => p.IsActive && p.IsDefault);
            return prompt?.Content ?? "Sən XezerAI-sın, dünyanın ən ağıllı süni intellekti.";
        }

        public async Task<(string response, int tokens)> ChatAsync(
            List<(string role, string content)> history,
            string userMessage,
            string model = "gpt-4o")
        {
            var systemPrompt = await GetSystemPromptAsync();

            var messages = new List<object>
            {
                new { role = "system", content = systemPrompt }
            };

            foreach (var (role, content) in history)
                messages.Add(new { role, content });

            messages.Add(new { role = "user", content = userMessage });

            var requestBody = new
            {
                model = model,
                messages = messages,
                max_tokens = int.Parse(_config["OpenAI:MaxTokens"] ?? "4096"),
                temperature = 0.7,
                stream = false
            };

            var json = JsonConvert.SerializeObject(requestBody);
            var content2 = new StringContent(json, Encoding.UTF8, "application/json");
            var baseUrl = _config["OpenAI:BaseUrl"] ?? "https://api.openai.com/v1";
            var response = await _httpClient.PostAsync($"{baseUrl}/chat/completions", content2);
            var responseString = await response.Content.ReadAsStringAsync();

            dynamic? result = JsonConvert.DeserializeObject(responseString);
            string aiMessage = result?.choices?[0]?.message?.content ?? "Xəta baş verdi.";
            int tokens = result?.usage?.total_tokens ?? 0;

            return (aiMessage, tokens);
        }
    }
}
