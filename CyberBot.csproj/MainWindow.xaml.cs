using System;
using System.Media;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.IO;
using CyberBot.Models;
using CyberBot.Services;

namespace CyberBot
{
    public partial class MainWindow : Window
    {
        private readonly ChatbotEngine _engine;
        private readonly TypingAnimator _animator;
        private bool _awaitingName = true;

        private const string AsciiLogo =
@"  ██████╗██╗   ██╗██████╗ ███████╗██████╗
 ██╔════╝╚██╗ ██╔╝██╔══██╗██╔════╝██╔══██╗
 ██║      ╚████╔╝ ██████╔╝█████╗  ██████╔╝
 ██║       ╚██╔╝  ██╔══██╗██╔══╝  ██╔══██╗
 ╚██████╗   ██║   ██████╔╝███████╗██║  ██║
  ╚═════╝   ╚═╝   ╚═════╝ ╚══════╝╚═╝  ╚═╝
         AWARENESS  BOT  v2.0";

        public MainWindow()
        {
            InitializeComponent();
            _engine = new ChatbotEngine();
            _animator = new TypingAnimator();
            AsciiArtBlock.Text = AsciiLogo;
            Loaded += async (_, _) => await OnStartupAsync();
        }

        private async Task OnStartupAsync()
        {
            PlayVoiceGreeting();
            await Task.Delay(400);
            await AppendBotMessageAsync(
                "╔══════════════════════════════════════════╗\n" +
                "║   Welcome to the Cybersecurity Awareness  ║\n" +
                "║   Bot — your personal security adviser.   ║\n" +
                "╚══════════════════════════════════════════╝",
                "#00FF88");
            await Task.Delay(600);
            await AppendBotMessageAsync("Before we begin, what's your name?", "#00BFFF");
        }

        private void PlayVoiceGreeting()
        {
            try
            {
                var synth = new System.Speech.Synthesis.SpeechSynthesizer();
                synth.SetOutputToDefaultAudioDevice();
                synth.SpeakAsync("Hello! Welcome to the Cybersecurity Awareness Bot. I am here to help you stay safe online.");
            }
            catch { /* skip if speech engine unavailable */ }
        }
        private async void SendMessage()
        {
            string raw = InputBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(raw)) return;

            InputBox.Clear();
            AppendUserMessage(raw);

            if (_awaitingName)
            {
                _awaitingName = false;
                _engine.SetUserName(raw);
                UserNameLabel.Text = raw.ToUpper();

                await Task.Delay(300);
                await AppendBotMessageAsync(
                    $"Great to meet you, {raw}! 👋\n\n" +
                    "I can help you with:\n" +
                    "  🔐  Password safety\n" +
                    "  🎣  Phishing awareness\n" +
                    "  🌐  Safe browsing habits\n" +
                    "  🔒  Privacy protection\n" +
                    "  🦠  Malware & viruses\n" +
                    "  📡  Online scams\n\n" +
                    "What would you like to know about?");
                return;
            }

            var result = _engine.GetResponse(raw);

            MoodLabel.Text = result.Mood.ToUpper();
            MoodLabel.Foreground = result.Mood switch
            {
                "worried" => new SolidColorBrush(Color.FromRgb(0xFF, 0xB3, 0x00)),
                "frustrated" => new SolidColorBrush(Color.FromRgb(0xFF, 0x44, 0x44)),
                "curious" => new SolidColorBrush(Color.FromRgb(0x00, 0xBF, 0xFF)),
                "happy" => new SolidColorBrush(Color.FromRgb(0x00, 0xFF, 0x88)),
                _ => new SolidColorBrush(Color.FromRgb(0x90, 0xA0, 0xB0))
            };

            if (!string.IsNullOrEmpty(result.Topic))
                TopicLabel.Text = result.Topic.ToUpper();

            await Task.Delay(200);
            await AppendBotMessageAsync(result.Text, "#E0F0FF");
        }

        private void AppendUserMessage(string text)
        {
            var bubble = MessageBubble.CreateUser(text);
            ChatPanel.Children.Add(bubble);
            ScrollToBottom();
        }

        private async Task AppendBotMessageAsync(string text, string hexColor = "#E0F0FF")
        {
            var indicator = MessageBubble.CreateTypingIndicator();
            ChatPanel.Children.Add(indicator);
            ScrollToBottom();

            int delay = Math.Min(1800, 400 + text.Length * 4);
            await Task.Delay(delay);

            ChatPanel.Children.Remove(indicator);
            var bubble = MessageBubble.CreateBot(text, hexColor);
            ChatPanel.Children.Add(bubble);
            ScrollToBottom();
        }

        private void ScrollToBottom()
        {
            ChatScrollViewer.UpdateLayout();
            ChatScrollViewer.ScrollToBottom();
        }

        private void SendButton_Click(object sender, RoutedEventArgs e) => SendMessage();

        private void InputBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter) SendMessage();
        }

        private void InputBox_TextChanged(object sender, TextChangedEventArgs e) { }

        private void Chip_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn)
            {
                string label = btn.Content.ToString()!;
                int spaceIdx = label.IndexOf(' ');
                string topic = spaceIdx >= 0 ? label[(spaceIdx + 1)..] : label;
                InputBox.Text = topic;
                SendMessage();
            }
        }
    }
}