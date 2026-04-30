using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DotNetEnv;
using Google.GenAI;
using Google.GenAI.Types;

namespace AvaloniaApp;

public class GeminiService
{
    private readonly Client _client;
    private readonly List<Content> _history = new();

    public GeminiService()
    {
        var envPath = System.IO.Path.Combine(
            System.AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..", "..", "SK", ".env");
        Env.Load(System.IO.Path.GetFullPath(envPath));
        var key = System.Environment.GetEnvironmentVariable("GeminiAPIKey") ?? string.Empty;
        _client = new Client(apiKey: key);
    }

    public async Task<string> SendMessageAsync(string userMessage)
    {
        _history.Add(new Content { Role = "user", Parts = [new Part { Text = userMessage }] });

        var response = await _client.Models.GenerateContentAsync(
            model: "gemini-2.5-flash", contents: _history);

        var text = response.Candidates[0].Content.Parts[0].Text ?? string.Empty;

        _history.Add(new Content { Role = "model", Parts = [new Part { Text = text }] });
        return text;
    }

    public void ClearHistory() => _history.Clear();
}
