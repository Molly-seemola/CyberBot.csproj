namespace CyberBot.Models
{
    // This class is used to store the chatbot's response data
    public class BotResponse
    {
        // Stores the actual response text from the chatbot
        public string Text { get; set; } = "";

        // Stores the detected mood/sentiment of the user
        public string Mood { get; set; } = "neutral";

        // Stores the topic/category related to the response
        public string Topic { get; set; } = "";
    }
}