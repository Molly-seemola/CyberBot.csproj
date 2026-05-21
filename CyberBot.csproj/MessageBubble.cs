using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace CyberBot.Models
{
    public static class MessageBubble
    {
        public static UIElement CreateUser(string text)
        {
            var border = new Border
            {
                Background = new SolidColorBrush(Color.FromRgb(0x1E, 0x3A, 0x5F)),
                BorderBrush = new SolidColorBrush(Color.FromRgb(0x2A, 0x5A, 0x90)),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(10, 10, 2, 10),
                Padding = new Thickness(12, 8, 12, 8),
                Margin = new Thickness(80, 4, 8, 4),
                HorizontalAlignment = HorizontalAlignment.Right,
                MaxWidth = 560
            };

            var stack = new StackPanel();
            stack.Children.Add(new TextBlock
            {
                Text = "YOU",
                Foreground = new SolidColorBrush(Color.FromRgb(0x5A, 0xA0, 0xD0)),
                FontFamily = new FontFamily("Consolas"),
                FontSize = 9,
                Margin = new Thickness(0, 0, 0, 3)
            });
            stack.Children.Add(new TextBlock
            {
                Text = text,
                Foreground = new SolidColorBrush(Color.FromRgb(0xE0, 0xF0, 0xFF)),
                FontFamily = new FontFamily("Consolas"),
                FontSize = 13,
                TextWrapping = TextWrapping.Wrap,
                LineHeight = 20
            });

            border.Child = stack;
            return border;
        }

        public static UIElement CreateBot(string text, string hexColor = "#E0F0FF")
        {
            var outerStack = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                Margin = new Thickness(8, 4, 80, 4),
                HorizontalAlignment = HorizontalAlignment.Left
            };

            var avatar = new Border
            {
                Width = 32,
                Height = 32,
                CornerRadius = new CornerRadius(16),
                Background = new SolidColorBrush(Color.FromRgb(0x0F, 0x28, 0x45)),
                BorderBrush = new SolidColorBrush(Color.FromRgb(0x00, 0xFF, 0x88)),
                BorderThickness = new Thickness(1),
                Margin = new Thickness(0, 0, 8, 0),
                VerticalAlignment = VerticalAlignment.Top
            };
            avatar.Child = new TextBlock
            {
                Text = "⬡",
                Foreground = new SolidColorBrush(Color.FromRgb(0x00, 0xFF, 0x88)),
                FontSize = 14,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            };

            var border = new Border
            {
                Background = new SolidColorBrush(Color.FromRgb(0x0F, 0x16, 0x28)),
                BorderBrush = new SolidColorBrush(Color.FromRgb(0x1E, 0x3A, 0x5F)),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(2, 10, 10, 10),
                Padding = new Thickness(12, 8, 12, 8),
                MaxWidth = 560
            };

            var stack = new StackPanel();
            stack.Children.Add(new TextBlock
            {
                Text = "CYBERBOT",
                Foreground = new SolidColorBrush(Color.FromRgb(0x00, 0xFF, 0x88)),
                FontFamily = new FontFamily("Consolas"),
                FontSize = 9,
                Margin = new Thickness(0, 0, 0, 3)
            });

            stack.Children.Add(BuildRichText(text, hexColor));

            stack.Children.Add(new TextBlock
            {
                Text = DateTime.Now.ToString("HH:mm"),
                Foreground = new SolidColorBrush(Color.FromRgb(0x3A, 0x5A, 0x7A)),
                FontFamily = new FontFamily("Consolas"),
                FontSize = 9,
                Margin = new Thickness(0, 4, 0, 0),
                HorizontalAlignment = HorizontalAlignment.Right
            });

            border.Child = stack;
            outerStack.Children.Add(avatar);
            outerStack.Children.Add(border);
            return outerStack;
        }

        public static UIElement CreateTypingIndicator()
        {
            var outerStack = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                Margin = new Thickness(8, 4, 80, 4),
                HorizontalAlignment = HorizontalAlignment.Left
            };

            var border = new Border
            {
                Background = new SolidColorBrush(Color.FromRgb(0x0F, 0x16, 0x28)),
                BorderBrush = new SolidColorBrush(Color.FromRgb(0x1E, 0x3A, 0x5F)),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(2, 10, 10, 10),
                Padding = new Thickness(14, 10, 14, 10)
            };

            border.Child = new TextBlock
            {
                Text = "● ● ●",
                Foreground = new SolidColorBrush(Color.FromRgb(0x00, 0xFF, 0x88)),
                FontFamily = new FontFamily("Consolas"),
                FontSize = 14
            };

            outerStack.Children.Add(border);
            return outerStack;
        }

        private static TextBlock BuildRichText(string text, string hexColor)
        {
            var tb = new TextBlock
            {
                FontFamily = new FontFamily("Consolas"),
                FontSize = 13,
                TextWrapping = TextWrapping.Wrap,
                LineHeight = 20
            };

            var color = (Color)ColorConverter.ConvertFromString(hexColor);
            var parts = text.Split(new[] { "**" }, StringSplitOptions.None);
            bool bold = false;

            foreach (var part in parts)
            {
                if (string.IsNullOrEmpty(part)) { bold = !bold; continue; }

                var run = new System.Windows.Documents.Run(part)
                {
                    Foreground = bold
                        ? new SolidColorBrush(Color.FromRgb(0x00, 0xFF, 0x88))
                        : new SolidColorBrush(color),
                    FontWeight = bold ? FontWeights.Bold : FontWeights.Normal
                };
                tb.Inlines.Add(run);
                bold = !bold;
            }
            return tb;
        }
    }
}