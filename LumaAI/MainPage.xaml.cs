using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Windows.Data.Json;
using Windows.System;
using Windows.UI;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Input;
using Windows.UI.Xaml.Media;

namespace LumaAI
{
    public sealed partial class MainPage : Page
    {
        private const string ApiUrl =
            "https://lumaai-compat-proxy.onrender.com/chat";

        private static readonly HttpClient Client = new HttpClient();
        private readonly List<ChatMessage> _history = new List<ChatMessage>();

        public MainPage()
        {
            InitializeComponent();
            AddBubble("Привет! Я LumaAI. Чем могу помочь?", false);
        }

        private async void SendButton_Click(object sender, RoutedEventArgs e)
        {
            await SendMessageAsync();
        }

        private async void MessageInput_KeyDown(object sender, KeyRoutedEventArgs e)
        {
            if (e.Key == VirtualKey.Enter)
            {
                e.Handled = true;
                await SendMessageAsync();
            }
        }

        private async Task SendMessageAsync()
        {
            string message = MessageInput.Text.Trim();

            if (string.IsNullOrWhiteSpace(message) || !SendButton.IsEnabled)
                return;

            MessageInput.Text = "";
            AddBubble(message, true);
            SendButton.IsEnabled = false;

            TextBlock typing = new TextBlock
            {
                Text = "LumaAI печатает...",
                Foreground = new SolidColorBrush(Color.FromArgb(255, 169, 155, 255)),
                Margin = new Thickness(10, 5, 10, 5),
                FontSize = 14
            };

            MessagesPanel.Children.Add(typing);
            ScrollToBottom();

            try
            {
                JsonObject request = new JsonObject();
                request.Add("message", JsonValue.CreateStringValue(message));

                JsonArray history = new JsonArray();
                int start = Math.Max(0, _history.Count - 12);

                for (int i = start; i < _history.Count; i++)
                {
                    JsonObject item = new JsonObject();
                    item.Add("role", JsonValue.CreateStringValue(_history[i].Role));
                    item.Add("content", JsonValue.CreateStringValue(_history[i].Content));
                    history.Add(item);
                }

                request.Add("history", history);

                using (StringContent content = new StringContent(
                    request.Stringify(),
                    Encoding.UTF8,
                    "application/json"))
                {
                    using (HttpResponseMessage response = await Client.PostAsync(ApiUrl, content))
                    {
                        string responseText = await response.Content.ReadAsStringAsync();

                        if (!response.IsSuccessStatusCode)
                            throw new Exception("HTTP " + (int)response.StatusCode);

                        JsonObject result = JsonObject.Parse(responseText);
                        string reply = "Сервер вернул пустой ответ.";

                        if (result.ContainsKey("reply"))
                            reply = result["reply"].GetString();

                        _history.Add(new ChatMessage("user", message));
                        _history.Add(new ChatMessage("assistant", reply));

                        while (_history.Count > 12)
                            _history.RemoveAt(0);

                        MessagesPanel.Children.Remove(typing);
                        AddBubble(reply, false);
                    }
                }
            }
            catch (Exception ex)
            {
                MessagesPanel.Children.Remove(typing);
                AddBubble("Ошибка соединения: " + ex.Message, false);
            }
            finally
            {
                SendButton.IsEnabled = true;
                MessageInput.Focus(FocusState.Programmatic);
            }
        }

        private void AddBubble(string text, bool isUser)
        {
            Border bubble = new Border
            {
                Background = new SolidColorBrush(
                    isUser
                    ? Color.FromArgb(255, 121, 101, 237)
                    : Color.FromArgb(255, 37, 38, 49)),
                CornerRadius = new CornerRadius(14),
                Padding = new Thickness(14, 10, 14, 10),
                Margin = new Thickness(5),
                MaxWidth = 560,
                HorizontalAlignment = isUser
                    ? HorizontalAlignment.Right
                    : HorizontalAlignment.Left
            };

            TextBlock messageText = new TextBlock
            {
                Text = text,
                TextWrapping = TextWrapping.Wrap,
                Foreground = new SolidColorBrush(Colors.White),
                FontSize = 16
            };

            bubble.Child = messageText;
            MessagesPanel.Children.Add(bubble);
            ScrollToBottom();
        }

        private void ScrollToBottom()
        {
            MessagesScroll.UpdateLayout();
            MessagesScroll.ChangeView(null, MessagesScroll.ExtentHeight, null);
        }

        private void NewChatButton_Click(object sender, RoutedEventArgs e)
        {
            _history.Clear();
            MessagesPanel.Children.Clear();
            AddBubble("Новый диалог. Чем могу помочь?", false);
        }

        private sealed class ChatMessage
        {
            public string Role { get; private set; }
            public string Content { get; private set; }

            public ChatMessage(string role, string content)
            {
                Role = role;
                Content = content;
            }
        }
    }
}
