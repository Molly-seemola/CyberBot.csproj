using CyberBot.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Media;

namespace CyberBot.Services
{
    // Main chatbot logic class
    public class ChatbotEngine
    {
        // Stores the user's name
        private string _userName = "User";

        // Stores the last topic discussed
        private string _lastTopic = "";

        // Stores the most frequently discussed topic
        private string _favouriteTopic = "";

        // Counts total messages sent by the user
        private int _messageCount = 0;

        // Keeps track of all topics visited
        private readonly List<string> _visitedTopics = new();

        // Random object used for random responses
        private readonly Random _rng = new();

        // Dictionary storing chatbot responses for each topic
        private readonly Dictionary<string, List<string>> _responses = new()
        {
            ["password"] = new List<string>
            {
                "🔐 Use a **passphrase** of at least 16 characters — something like \"RedTiger!Jumps@River\" is far harder to crack than \"P@ssw0rd\".",
                "🔐 Never reuse passwords across sites. A breach on one site gives attackers access to all others if you reuse credentials.",
                "🔐 Enable a **password manager** (Bitwarden is free & open-source). It generates and stores unique passwords so you don't have to remember them.",
                "🔐 Change passwords immediately if you get a breach notification. Check haveibeenpwned.com to see if your email has been exposed.",
                "🔐 Turn on **multi-factor authentication (MFA)** wherever possible — even if your password is stolen, attackers can't log in without your second factor."
            },

            ["phishing"] = new List<string>
            {
                "🎣 Check the sender's email address carefully — scammers use addresses like \"support@amaz0n-help.com\" to trick you.",
                "🎣 Hover over links before clicking. If the URL doesn't match the company's real domain, it's likely a phishing attempt.",
                "🎣 Legitimate organisations NEVER ask for your password or payment details via email. Treat such requests as red flags.",
                "🎣 Watch for urgency tactics — 'Your account will be closed in 24 hours!' is a classic pressure technique used in phishing.",
                "🎣 When in doubt, go directly to the website by typing the URL yourself rather than clicking any link in the email."
            },

            ["privacy"] = new List<string>
            {
                "🔒 Review your social media privacy settings. Most platforms default to public — make sure only trusted people can see your personal info.",
                "🔒 Use a VPN on public Wi-Fi to encrypt your traffic and prevent eavesdropping on coffee shop or airport networks.",
                "🔒 Limit what apps can access. Many apps request camera, microphone, and location even when they don't need them.",
                "🔒 Use a private/incognito browser mode or Firefox with privacy extensions to reduce tracking cookies.",
                "🔒 Be cautious about what you share online — even deleted posts can be screenshotted and shared by others."
            },

            ["browsing"] = new List<string>
            {
                "🌐 Look for **HTTPS** (the padlock icon) in the address bar before entering any personal or payment information.",
                "🌐 Keep your browser and its extensions updated — outdated software is a primary target for drive-by malware attacks.",
                "🌐 Use an ad blocker like uBlock Origin. Malicious ads (malvertising) can infect your system just by being displayed.",
                "🌐 Avoid downloading software from unofficial sources. Stick to official websites or trusted app stores.",
                "🌐 Clear your browser cache and cookies regularly to remove stored session tokens that could be hijacked."
            },

            ["malware"] = new List<string>
            {
                "🦠 Install reputable antivirus software and keep it updated. Windows Defender is surprisingly capable and free.",
                "🦠 Never open email attachments you weren't expecting — even if they appear to come from a known contact.",
                "🦠 Ransomware encrypts your files and demands payment. The best defence is regular offline backups (3-2-1 rule).",
                "🦠 Avoid using USB drives of unknown origin. Attackers have left infected USB drives in car parks hoping people will plug them in.",
                "🦠 Keep your operating system and applications patched. Most malware exploits known vulnerabilities that already have fixes available."
            },

            ["scam"] = new List<string>
            {
                "📡 If an offer sounds too good to be true, it is. Lottery wins, crypto giveaways, and inheritance emails are classic scam formats.",
                "📡 Tech support scams often start with a pop-up claiming your PC is infected. Microsoft and Apple will NEVER call you unsolicited.",
                "📡 Romance scammers build emotional relationships over weeks before asking for money. Verify people's identities first.",
                "📡 Verify phone numbers independently before calling back. Scammers spoof legitimate numbers to gain trust.",
                "📡 If someone asks you to pay via gift cards or cryptocurrency, stop — that is a universal scam payment method."
            },

            ["2fa"] = new List<string>
            {
                "🛡️ Two-factor authentication (2FA) adds a second verification step — even a stolen password won't grant access without it.",
                "🛡️ Use an authenticator app (Google Authenticator, Authy) rather than SMS codes — SIM-swapping attacks can intercept SMS.",
                "🛡️ Hardware security keys (like YubiKey) offer the strongest form of 2FA and are immune to phishing."
            },

            ["vpn"] = new List<string>
            {
                "📶 A VPN encrypts your internet traffic, hiding it from your ISP and hackers on public Wi-Fi.",
                "📶 Not all VPNs are equal — avoid free VPNs that log and sell your data. Reputable paid options include Mullvad and ProtonVPN.",
                "📶 A VPN won't make you anonymous — it shifts trust from your ISP to the VPN provider."
            },

            ["how are you"] = new List<string>
            {
                "I'm running at full capacity and ready to keep you safe online! 🛡️",
                "All systems operational! Ask me anything about staying secure. 🔐",
                "Fully online and threat-aware. How can I help protect you today?"
            },

            ["purpose"] = new List<string>
            {
                "My purpose is to help everyday users understand cybersecurity threats and adopt safer habits online.",
                "I'm here to make cybersecurity knowledge accessible — no jargon, just practical advice.",
                "I exist to bridge the gap between complex security concepts and actions you can take right now."
            },

            ["what can you do"] = new List<string>
            {
                "I can advise you on: passwords, phishing, safe browsing, malware, privacy, scams, VPNs, and 2FA. Just ask!",
                "Topics I cover: password safety, phishing detection, privacy, malware prevention, online scams, and more."
            }
        };

        // Words used to detect worried sentiment
        private readonly string[] _worriedWords =
        {
            "worried", "scared", "afraid", "anxious", "panic",
            "hacked", "breached", "leaked", "compromised", "help"
        };

        // Words used to detect frustration
        private readonly string[] _frustratedWords =
        {
            "annoying", "frustrat", "useless", "stupid",
            "hate", "angry", "terrible", "worst"
        };

        // Words used to detect curiosity
        private readonly string[] _curiousWords =
        {
            "how", "why", "what", "explain",
            "tell me", "curious", "wonder", "interesting", "learn"
        };

        // Words used to detect happiness
        private readonly string[] _happyWords =
        {
            "great", "thanks", "thank you", "awesome",
            "excellent", "helpful", "love", "perfect", "good"
        };

        // Follow-up phrases to continue previous topic
        private readonly string[] _followUpTriggers =
        {
            "tell me more", "more", "explain more",
            "another tip", "give me a tip", "go on",
            "continue", "expand"
        };

        // Sets the username entered by the user
        public void SetUserName(string name) => _userName = name.Trim();

        // Main method that generates chatbot responses
        public BotResponse GetResponse(string input)
        {
            // Increase message counter
            _messageCount++;

            // Convert user input to lowercase and remove spaces
            string lower = input.ToLower().Trim();

            // Detect user's mood
            string mood = DetectSentiment(lower);

            // If user asks for more information on previous topic
            if (IsFollowUp(lower) && !string.IsNullOrEmpty(_lastTopic))
                return BuildResponse(GetRandomResponse(_lastTopic), mood, _lastTopic);

            // Check if message matches a cybersecurity topic
            string? matchedTopic = MatchKeyword(lower);

            if (matchedTopic != null)
            {
                // Save last discussed topic
                _lastTopic = matchedTopic;

                // Track visited topics
                TrackTopic(matchedTopic);

                // Personalise the response
                string response = PersonaliseResponse(GetRandomResponse(matchedTopic), mood);

                // Return chatbot response object
                return BuildResponse(response, mood, matchedTopic);
            }

            // Greeting responses
            if (ContainsAny(lower, "hello", "hi ", "hey", "good morning", "good afternoon"))
                return BuildResponse($"Hello, {_userName}! 👋 What cybersecurity topic can I help you with today?", mood, "");

            // Goodbye responses
            if (ContainsAny(lower, "bye", "goodbye", "exit", "quit"))
                return BuildResponse($"Stay safe online, {_userName}! Remember: think before you click. 🛡️", mood, "");

            // Thank you responses
            if (ContainsAny(lower, "thank", "thanks"))
                return BuildResponse(ThankYouResponse(), mood, "");

            // Suggest favourite topic after several messages
            if (_messageCount == 5 && !string.IsNullOrEmpty(_favouriteTopic))
                return BuildResponse($"By the way, {_userName}, your most-visited topic so far is **{_favouriteTopic}** — want to go deeper on that?", mood, "");

            // Default unknown response
            return BuildResponse(UnknownResponse(), mood, "");
        }

        // Matches keywords to chatbot topics
        private string? MatchKeyword(string lower)
        {
            if (ContainsAny(lower, "password", "passphrase", "credential")) return "password";
            if (ContainsAny(lower, "phish", "email scam", "fake email")) return "phishing";
            if (ContainsAny(lower, "privacy", "private", "personal data")) return "privacy";
            if (ContainsAny(lower, "brows", "safe browsing", "https", "website")) return "browsing";
            if (ContainsAny(lower, "malware", "virus", "ransomware", "trojan")) return "malware";
            if (ContainsAny(lower, "scam", "fraud", "fake", "deceive")) return "scam";
            if (ContainsAny(lower, "2fa", "two factor", "mfa", "authenticat")) return "2fa";
            if (ContainsAny(lower, "vpn", "virtual private")) return "vpn";

            return null;
        }

        // Detects user's mood/sentiment
        private string DetectSentiment(string lower)
        {
            if (_worriedWords.Any(w => lower.Contains(w))) return "worried";
            if (_frustratedWords.Any(w => lower.Contains(w))) return "frustrated";
            if (_happyWords.Any(w => lower.Contains(w))) return "happy";
            if (_curiousWords.Any(w => lower.Contains(w))) return "curious";

            return "neutral";
        }

        // Checks if user wants more information
        private bool IsFollowUp(string lower) => _followUpTriggers.Any(t => lower.Contains(t));

        // Returns a random response from a topic
        private string GetRandomResponse(string topic)
        {
            if (!_responses.ContainsKey(topic))
                return "I don't have specific info on that yet!";

            var list = _responses[topic];

            return list[_rng.Next(list.Count)];
        }

        // Personalises chatbot responses based on mood
        private string PersonaliseResponse(string response, string mood) => mood switch
        {
            "worried" => $"I understand you're concerned, {_userName} — let me reassure you. " + response,
            "frustrated" => $"I hear you, {_userName}. Let's work through this together. " + response,
            "happy" => $"Glad you're in a good mood, {_userName}! Here's a tip: " + response,
            _ => response
        };

        // Creates and returns BotResponse object
        private BotResponse BuildResponse(string text, string mood, string topic)
            => new() { Text = text, Mood = mood, Topic = topic };

        // Tracks visited topics and determines favourite topic
        private void TrackTopic(string topic)
        {
            _visitedTopics.Add(topic);

            _favouriteTopic = _visitedTopics
                .GroupBy(t => t)
                .OrderByDescending(g => g.Count())
                .First().Key;
        }

        // Generates random thank-you responses
        private string ThankYouResponse() => _rng.Next(3) switch
        {
            0 => $"Happy to help, {_userName}! Stay vigilant out there. 🛡️",
            1 => "You're very welcome! Security is a journey, not a destination.",
            _ => $"Anytime, {_userName}! Feel free to ask me anything else."
        };

        // Generates random unknown responses
        private string UnknownResponse() => _rng.Next(4) switch
        {
            0 => $"Hmm, I'm not sure I follow, {_userName}. Try topics like 'passwords', 'phishing', or 'privacy'.",
            1 => "I didn't quite catch that. Try asking about malware, scams, or safe browsing.",
            2 => $"That's outside my knowledge, {_userName}. I specialise in cybersecurity topics.",
            _ => "Could you rephrase that? I'm best at cybersecurity topics."
        };

        // Checks if input contains any matching terms
        private bool ContainsAny(string input, params string[] terms)
            => terms.Any(t => input.Contains(t));
    }
}