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
    // Main window of the chatbot application
    public partial class MainWindow : Window
    {
        // Chatbot engine object that handles responses
        private readonly ChatbotEngine _engine;

        // Handles typing animations
        private readonly TypingAnimator _animator;

        // Tracks whether the bot is still waiting for the user's name
        private bool _awaitingName = true;

        // ASCII logo displayed at startup
        private const string AsciiLogo =
@"  ██████╗██╗   ██╗██████╗ ███████╗██████╗
 ██╔════╝╚██╗ ██╔╝██╔══██╗██╔════╝██╔══██╗
 ██║      ╚████╔╝ ██████╔╝█████╗  ██████╔╝
 ██║       ╚██╔╝  ██╔══██╗██╔══╝  ██╔══██╗
 ╚██████╗   ██║   ██████╔╝███████╗██║  ██║
  ╚═════╝   ╚═╝   ╚═════╝ ╚══════╝╚═╝  ╚═╝
         AWARENESS  BOT  v2.0";

        // Constructor for the main window
        public MainWindow()
        {
            InitializeComponent();

            // Create chatbot engine object
            _engine = new ChatbotEngine();

            // Create typing animation object
            _animator = new TypingAnimator();

            // Display ASCII logo
            AsciiArtBlock.Text = AsciiLogo;

            // Run startup method when the window loads
            Loaded += async (_, _) => await OnStartupAsync();
        }

        // Handles startup messages
        private async Task OnStartupAsync()
        {
            // Play voice greeting
            PlayVoiceGreeting();

            await Task.Delay(400);

            // Display welcome message
            await AppendBotMessageAsync(
                "╔══════════════════════════════════════════╗\n" +
                "║   Welcome to the Cybersecurity Awareness  ║\n" +
                "║   Bot — your personal security adviser.   ║\n" +
                "╚══════════════════════════════════════════╝",
                "#00FF88");

            await Task.Delay(600);

            // Ask user for their name
            await AppendBotMessageAsync("Before we begin, what's your name?", "#00BFFF");
        }

        // Plays text-to-speech greeting
        private void PlayVoiceGreeting()
        {
            try
            {
                // Create speech synthesizer object
                var synth = new System.Speech.Synthesis.SpeechSynthesizer();

                // Set output device
                synth.SetOutputToDefaultAudioDevice();

                // Speak greeting message
                synth.SpeakAsync("Hello! Welcome to the Cybersecurity Awareness Bot. I am here to help you stay safe online.");
            }
            catch
            {
                // Ignore errors if speech engine is unavailable
            }
        }

        // Sends a message to the chatbot
        private async void SendMessage()
        {
            // Get text entered by the user
            string raw = InputBox.Text.Trim();

            // Prevent empty messages
            if (string.IsNullOrWhiteSpace(raw)) return;

            // Clear input box
            InputBox.Clear();

            // Display user's message
            AppendUserMessage(raw);

            // Check if bot is waiting for username
            if (_awaitingName)
            {
                _awaitingName = false;

                // Save username
                _engine.SetUserName(raw);

                // Display username in UI
                UserNameLabel.Text = raw.ToUpper();

                await Task.Delay(300);

                // Display chatbot introduction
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

            // Get chatbot response
            var result = _engine.GetResponse(raw);

            // Display detected mood
            MoodLabel.Text = result.Mood.ToUpper();

            // Change mood label colour depending on mood
            MoodLabel.Foreground = result.Mood switch
            {
                "worried" => new SolidColorBrush(Color.FromRgb(0xFF, 0xB3, 0x00)),
                "frustrated" => new SolidColorBrush(Color.FromRgb(0xFF, 0x44, 0x44)),
                "curious" => new SolidColorBrush(Color.FromRgb(0x00, 0xBF, 0xFF)),
                "happy" => new SolidColorBrush(Color.FromRgb(0x00, 0xFF, 0x88)),
                _ => new SolidColorBrush(Color.FromRgb(0x90, 0xA0, 0xB0))
            };

            // Display topic if one exists
            if (!string.IsNullOrEmpty(result.Topic))
                TopicLabel.Text = result.Topic.ToUpper();

            await Task.Delay(200);

            // Display chatbot response
            await AppendBotMessageAsync(result.Text, "#E0F0FF");
        }

        // Adds a user message bubble to the chat
        private void AppendUserMessage(string text)
        {
            var bubble = MessageBubble.CreateUser(text);

            ChatPanel.Children.Add(bubble);

            ScrollToBottom();
        }

        // Adds chatbot message bubble to the chat
        private async Task AppendBotMessageAsync(string text, string hexColor = "#E0F0FF")
        {
            // Create typing indicator
            var indicator = MessageBubble.CreateTypingIndicator();

            ChatPanel.Children.Add(indicator);

            ScrollToBottom();

            // Simulate typing delay
            int delay = Math.Min(1800, 400 + text.Length * 4);

            await Task.Delay(delay);

            // Remove typing indicator
            ChatPanel.Children.Remove(indicator);

            // Create chatbot message bubble
            var bubble = MessageBubble.CreateBot(text, hexColor);

            ChatPanel.Children.Add(bubble);

            ScrollToBottom();
        }

        // Automatically scrolls chat to latest message
        private void ScrollToBottom()
        {
            ChatScrollViewer.UpdateLayout();
            ChatScrollViewer.ScrollToBottom();
        }

        // Handles send button click
        private void SendButton_Click(object sender, RoutedEventArgs e) => SendMessage();

        // Allows Enter key to send messages
        private void InputBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
                SendMessage();
        }

        // Event for text changes inside input box
        private void InputBox_TextChanged(object sender, TextChangedEventArgs e) { }

        // Handles quick-topic buttons/chips
        private void Chip_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn)
            {
                // Get button text
                string label = btn.Content.ToString()!;

                // Find first space in label
                int spaceIdx = label.IndexOf(' ');

                // Extract topic text
                string topic = spaceIdx >= 0 ? label[(spaceIdx + 1)..] : label;

                // Put topic into input box
                InputBox.Text = topic;

                // Send the message automatically
                SendMessage();
            }
        }
    }
}