using System;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;

namespace AvaloniaApp;

public partial class MainWindow : Window
{
    private readonly GeminiService _gemini = new();
    private bool _isLoading = false;

    public MainWindow()
    {
        InitializeComponent();
        AddWelcomeMessage();
    }

    private void AddWelcomeMessage()
    {
        AddBotBubble("Hello! I'm Gemini. How can I help you today?");
    }

    private async void SendButton_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        await SendMessage();
    }

    private async void InputBox_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter)
            await SendMessage();
    }

    private async void ClearButton_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        MessagesPanel.Children.Clear();
        _gemini.ClearHistory();
        AddWelcomeMessage();
    }

    private async Task SendMessage()
    {
        if (_isLoading) return;

        var text = InputBox.Text?.Trim();
        if (string.IsNullOrEmpty(text)) return;

        InputBox.Text = string.Empty;
        AddUserBubble(text);

        _isLoading = true;
        SendButton.IsEnabled = false;
        var typingBubble = AddTypingBubble();

        try
        {
            var reply = await _gemini.SendMessageAsync(text);

            await Dispatcher.UIThread.InvokeAsync(() =>
            {
                MessagesPanel.Children.Remove(typingBubble);
                AddBotBubble(reply);
                ScrollToBottom();
            });
        }
        catch (Exception ex)
        {
            await Dispatcher.UIThread.InvokeAsync(() =>
            {
                MessagesPanel.Children.Remove(typingBubble);
                AddBotBubble($"Error: {ex.Message}");
                ScrollToBottom();
            });
        }
        finally
        {
            _isLoading = false;
            SendButton.IsEnabled = true;
        }
    }

    private void AddUserBubble(string text)
    {
        var bubble = CreateBubble(text,
            background: "#89B4FA",
            foreground: "#1E1E2E",
            alignment: HorizontalAlignment.Right,
            isUser: true);
        MessagesPanel.Children.Add(bubble);
        ScrollToBottom();
    }

    private void AddBotBubble(string text)
    {
        var bubble = CreateBubble(text,
            background: "#313244",
            foreground: "#CDD6F4",
            alignment: HorizontalAlignment.Left,
            isUser: false);
        MessagesPanel.Children.Add(bubble);
        ScrollToBottom();
    }

    private Border AddTypingBubble()
    {
        var bubble = CreateBubble("Gemini is typing...",
            background: "#313244",
            foreground: "#6C7086",
            alignment: HorizontalAlignment.Left,
            isUser: false);
        MessagesPanel.Children.Add(bubble);
        ScrollToBottom();
        return bubble;
    }

    private Border CreateBubble(string text, string background, string foreground,
        HorizontalAlignment alignment, bool isUser)
    {
        var label = new TextBlock
        {
            Text = isUser ? "You" : "Gemini",
            FontSize = 11,
            FontWeight = FontWeight.SemiBold,
            Foreground = new SolidColorBrush(Color.Parse(isUser ? "#74C7EC" : "#A6E3A1")),
            Margin = new Avalonia.Thickness(0, 0, 0, 4)
        };

        var messageText = new TextBlock
        {
            Text = text,
            FontSize = 14,
            Foreground = new SolidColorBrush(Color.Parse(foreground)),
            TextWrapping = TextWrapping.Wrap,
            MaxWidth = 500
        };

        var content = new StackPanel { Spacing = 2 };
        content.Children.Add(label);
        content.Children.Add(messageText);

        var bubble = new Border
        {
            Background = new SolidColorBrush(Color.Parse(background)),
            CornerRadius = new Avalonia.CornerRadius(isUser ? 18 : 18),
            Padding = new Avalonia.Thickness(16, 10),
            Margin = new Avalonia.Thickness(isUser ? 80 : 0, 2, isUser ? 0 : 80, 2),
            HorizontalAlignment = alignment,
            Child = content
        };

        return bubble;
    }

    private void ScrollToBottom()
    {
        Dispatcher.UIThread.Post(() =>
        {
            MessagesScroll.ScrollToEnd();
        }, DispatcherPriority.Background);
    }
}
