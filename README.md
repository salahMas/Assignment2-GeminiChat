# Gemini Chat

![Banner](assets/banner.png)

A cross-platform desktop chat application powered by **Google Gemini AI**, built with **Avalonia UI** and **.NET 10**.  
Supports full conversation history — Gemini remembers the entire chat context.

---

## Screenshot

![Screenshot](assets/screenshot.png)

---

## Features

- **Real-time AI chat** powered by `gemini-2.5-flash`
- **Full conversation history** — Gemini remembers previous messages in the session
- **"Gemini is typing..."** indicator while waiting for a response
- **Clear Chat** button to reset the conversation
- Send messages with the **Enter** key or the **Send** button
- Beautiful **dark theme** UI (Catppuccin-inspired)
- **Cross-platform** — runs on macOS, Windows, and Linux

---

## Tech Stack

| Technology | Purpose |
|------------|---------|
| [Avalonia UI](https://avaloniaui.net/) v11 | Cross-platform desktop UI framework |
| [.NET 10](https://dotnet.microsoft.com/) | Runtime & language (C#) |
| [Google.GenAI](https://www.nuget.org/packages/Google.GenAI) | Gemini API SDK |
| [DotNetEnv](https://github.com/tonerdo/dotnet-env) | Loading API keys from `.env` file |

---

## Getting Started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- A [Google Gemini API key](https://aistudio.google.com/app/apikey) (free)

### Installation

1. **Clone the repository**
   ```bash
   git clone https://github.com/salahMas/GeminiChatApp.git
   cd GeminiChatApp
   ```

2. **Create your `.env` file** in the project root (or in the parent `SK/` folder if cloned alongside it):
   ```
   GeminiAPIKey=YOUR_GEMINI_API_KEY_HERE
   ```

3. **Run the app**
   ```bash
   dotnet run
   ```

---

## Project Structure

```
AvaloniaApp/
├── assets/
│   ├── banner.png          # README banner
│   └── screenshot.png      # App screenshot
├── App.axaml               # App-level styles & resources
├── App.axaml.cs            # App entry setup
├── GeminiService.cs        # Gemini API client with chat history
├── MainWindow.axaml        # Chat UI layout (XAML)
├── MainWindow.axaml.cs     # UI logic & message handling
├── Program.cs              # App entry point
└── AvaloniaApp.csproj      # Project file & NuGet packages
```

---

## How Chat History Works

The `GeminiService` maintains a `List<Content>` that grows with every message:

```csharp
// Each user message is added to history
history.Add(new Content { Role = "user", Parts = [new Part { Text = userMessage }] });

// The full history is sent with every request
var response = await _client.Models.GenerateContentAsync(
    model: "gemini-2.5-flash", contents: history);

// Gemini's reply is also saved to history
history.Add(new Content { Role = "model", Parts = [new Part { Text = text }] });
```

This means Gemini can refer back to anything said earlier in the conversation.

---

## License

MIT License — free to use and modify.
