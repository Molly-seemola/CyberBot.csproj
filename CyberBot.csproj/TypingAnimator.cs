using System.Threading.Tasks;
using System.Windows.Controls;

namespace CyberBot.Services
{
    // Handles typing animation effect for chatbot messages
    public class TypingAnimator
    {
        // Displays text one character at a time
        public async Task AnimateTextAsync(TextBlock target, string fullText, int delayMs = 18)
        {
            // Clear existing text
            target.Text = "";

            // Loop through each character
            foreach (char c in fullText)
            {
                // Add one character at a time
                target.Text += c;

                // Wait before showing next character
                await Task.Delay(delayMs);
            }
        }
    }
}