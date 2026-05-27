using Microsoft.Extensions.Configuration;
using System.Text;
using System.Text.Json;

namespace MCQ_Generator
{
    public class OpenAIService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;

        public OpenAIService(
            HttpClient httpClient,
            IConfiguration configuration)
        {
            _httpClient = httpClient;
            _configuration = configuration;
        }

        public async Task<string> GenerateQuiz(QuizRequest request)
        {
            var apiKey = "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";

            var prompt = $@"
Generate {request.NumQuestions} MCQ questions.

Subject: {request.Subject}
Topic: {request.Topic}
Difficulty: {request.Difficulty}

Rules:
- 4 options
- 1 correct answer
- Return only JSON

Format:
[
 {{
   ""question"": """",
   ""options"": ["""", """", """", """"],
   ""answer"": """"
 }}
]
";

            var requestBody = new
            {
                model = "gpt-4o-mini",
                messages = new object[]
                {
                new
                {
                    role = "system",
                    content = "You generate exam-quality MCQs."
                },
                new
                {
                    role = "user",
                    content = prompt
                }
                },
                temperature = 0.7
            };

            var json = JsonSerializer.Serialize(requestBody);

            var httpRequest = new HttpRequestMessage(
                HttpMethod.Post,
                "https://api.openai.com/v1/chat/completions"
            );

            httpRequest.Headers.Add("Authorization", $"Bearer {apiKey}");

            httpRequest.Content = new StringContent(
                json,
                Encoding.UTF8,
                "application/json"
            );

            var response = await _httpClient.SendAsync(httpRequest);

            response.EnsureSuccessStatusCode();

            var responseContent = await response.Content.ReadAsStringAsync();

            using JsonDocument doc =
                JsonDocument.Parse(responseContent);

            var result = doc
                .RootElement
                .GetProperty("choices")[0]
                .GetProperty("message")
                .GetProperty("content")
                .GetString();

            return result;
        }
    }
}
