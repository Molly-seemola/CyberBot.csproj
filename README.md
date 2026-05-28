 CyberBot — Cybersecurity Awareness Chatbot (Part 2)

A WPF desktop GUI application that educates users on cybersecurity topics through a polished, conversational interface — built as a continuation of the Part 1 console chatbot.

 Overview

CyberBot Part 2 converts the console chatbot into a full **WPF GUI application** with advanced features including keyword recognition, random responses, sentiment detection, memory/recall, and a professional dark-themed interface.

 Features

- 🖥️ **WPF GUI** — Dark cyberpunk-themed interface with custom chat bubbles and avatars
- 🔊 **Voice Greeting** — Plays spoken greeting on launch using `System.Speech`
- 🎨 **ASCII Art Logo** — Displayed in the application header panel
- 👤 **Personalised Chat** — Asks for your name and uses it throughout the conversation
- 🔑 **Keyword Recognition** — Detects 8 cybersecurity topics automatically
- 🔀 **Random Responses** — Multiple unique responses per topic, selected randomly
- 💬 **Conversation Flow** — Follow-up phrases continue the last topic naturally
- 🧠 **Memory & Recall** — Remembers your name and tracks your favourite topic
- 😊 **Sentiment Detection** — Detects worried, frustrated, curious, or happy moods
- ✅ **Input Validation** — Handles empty input and unknown queries gracefully
- ⚡ **Quick Chips** — One-click topic buttons for fast navigation
- 📊 **HUD Panel** — Live display of user name, detected mood, and current topic

---

## Cybersecurity Topics Covered

| Topic | Keywords Detected |
|---|---|
| 🔐 Passwords | password, passphrase, credential |
| 🎣 Phishing | phishing, email scam, fake email |
| 🔒 Privacy | privacy, private, personal data |
| 🌐 Safe Browsing | browsing, https, website, internet |
| 🦠 Malware | malware, virus, ransomware, trojan |
| 📡 Scams | scam, fraud, fake, deceive |
| 🛡️ Two-Factor Auth | 2fa, mfa, two factor, authenticator |
| 📶 VPN | vpn, virtual private |

---

## Files

| File | Purpose |
|---|---|
| `App.xaml` | Application entry point |
| `App.xaml.cs` | Application code-behind |
| `MainWindow.xaml` | Full GUI layout (XAML) |
| `MainWindow.xaml.cs` | Window logic and startup sequence |
| `Models/BotResponse.cs` | Response data model |
| `Models/MessageBubble.cs` | Chat bubble UI factory |
| `Services/ChatbotEngine.cs` | All chatbot brain logic |
| `Services/TypingAnimator.cs` | Typing animation helper |
| `Assets/greeting.wav` | Voice greeting audio file |

---

## How to Run

1. **Clone the repository**
   ```
   git clone https://github.com/YOUR_USERNAME/CyberBot.git
   cd CyberBot
   ```

2. **Install the required NuGet package**
   - Right-click project → Manage NuGet Packages
   - Search `System.Speech` → Install

3. **Build and run**
   ```
   dotnet run
   ```
   Or open `CyberBot.csproj` in Visual Studio and press **F5**

4. **Add voice greeting** *(optional)*
   - Place a `greeting.wav` file in the `Assets/` folder
   - If absent, the app uses Windows text-to-speech automatically

---

## Example Interaction

```
[BOT]  Welcome to the Cybersecurity Awareness Bot!
[BOT]  Before we begin, what's your name?
[YOU]  Molly
[BOT]  Great to meet you, Molly! 👋
       I can help you with:
         🔐 Password safety
         🎣 Phishing awareness
         🌐 Safe browsing habits
         🔒 Privacy protection
         🦠 Malware & viruses
         📡 Online scams

[YOU]  tell me about phishing
[BOT]  🎣 Hover over links before clicking.
       If the URL doesn't match the company's
       real domain, it's likely a phishing attempt.

[YOU]  tell me more
[BOT]  🎣 Legitimate organisations NEVER ask for
       your password via email. Treat such
       requests as red flags.

[YOU]  I'm worried I've been hacked
[BOT]  I understand you're concerned, Molly —
       let me reassure you...
```

---

## Quick Chip Buttons

| Chip | Topic |
|---|---|
| 🔐 passwords | Password safety tips |
| 🎣 phishing | Phishing detection |
| 🔒 privacy | Privacy protection |
| 🌐 safe browsing | Safe browsing habits |
| 🦠 malware | Malware prevention |
| 📡 scams | Online scam awareness |
| 💡 give me a tip | Random cybersecurity tip |
| 🔄 tell me more | Continue last topic |

---

## Requirements

- .NET 8.0 or later
- Windows OS (WPF requires Windows)
- Visual Studio 2022 (recommended)
- `System.Speech` NuGet package

---

## GitHub Requirements

- Minimum **6 commits** with meaningful messages
- At least **2 releases/tags**

### Suggested Commit Messages
```
feat: initial WPF project setup and layout
feat: add ChatbotEngine with keyword recognition
feat: implement random responses and conversation flow
feat: add sentiment detection and personalised responses
feat: implement memory/recall and topic tracking
feat: add MessageBubble factory and typing indicator
fix: input validation and edge case handling
docs: add README and project structure
```

---

## CI/CD

GitHub Actions workflow runs automatically on every push:
- Restores dependencies
- Builds the project
- Publishes a release build

Workflow file: `.github/workflows/dotnet.yml`

---

## Author

**Seemola Mamoloko Molly**
PROG6221 — POE Part 2
Date: 09-04-2026

---

*Part 2 of 3 — Cybersecurity Awareness Bot (PROG6221 POE)*
