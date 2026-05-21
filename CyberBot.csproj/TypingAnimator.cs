using System.Threading.Tasks;
using System.Windows.Controls;

namespace CyberBot.Services
{
    public class TypingAnimator
    {
        public async Task AnimateTextAsync(TextBlock target, string fullText, int delayMs = 18)
        {
            target.Text = "";
            foreach (char c in fullText)
            {
                target.Text += c;
                await Task.Delay(delayMs);
            }
        }
    }
}