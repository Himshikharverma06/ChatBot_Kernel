# 🤖 Semantic Kernel Chatbot (Claude)

A conversational AI chatbot built with **C# .NET 8**, **Microsoft Semantic Kernel**, and **Anthropic Claude**. Supports streaming responses, multi-turn conversation memory, and extensible plugins that Claude calls automatically.

---

## 📋 Table of Contents

1. [Prerequisites](#prerequisites)
2. [Installation](#installation)
3. [Configuration](#configuration)
4. [Running the Chatbot](#running-the-chatbot)
5. [Chat Commands](#chat-commands)
6. [Project Structure](#project-structure)
7. [How It Works](#how-it-works)
8. [Adding Custom Plugins](#adding-custom-plugins)
9. [Changing the Claude Model](#changing-the-claude-model)
10. [Troubleshooting](#troubleshooting)
11. [FAQ](#faq)

---

## Prerequisites

Before you begin, make sure you have the following installed:

### 1. .NET 8 SDK
Download from: https://dotnet.microsoft.com/download/dotnet/8.0

Verify installation:
```bash
dotnet --version
# Should output: 8.x.x
```

### 2. Visual Studio Code
Download from: https://code.visualstudio.com/

### 3. VS Code Extensions (Required)
Install these from the Extensions panel (Ctrl+Shift+X / Cmd+Shift+X):

| Extension | ID | Purpose |
|---|---|---|
| C# Dev Kit | ms-dotnettools.csdevkit | Full C# IDE features |
| C# | ms-dotnettools.csharp | Language support |
| .NET Install Tool | ms-dotnettools.vscode-dotnet-runtime | Runtime management |

> **Tip:** When you open this project, VS Code will automatically prompt you to install all recommended extensions. Click **Install All**.

### 4. Anthropic API Key
1. Go to https://console.anthropic.com
2. Sign in or create an account
3. Navigate to **API Keys** → **Create Key**
4. Copy the key (starts with sk-ant-...)

---

## Installation

### Step 1 — Download & Extract

Download the SemanticKernelChatbot.zip file and extract it to a folder of your choice:

```
Documents/
└── SemanticKernelChatbot/   ← extracted folder
    ├── Program.cs
    ├── Plugins/
    ├── .vscode/
    └── README.md
```

### Step 2 — Open in VS Code

**Option A — From terminal:**
```bash
cd path/to/SemanticKernelChatbot
code .
```

**Option B — From VS Code:**
- Go to **File → Open Folder**
- Select the SemanticKernelChatbot folder

### Step 3 — Restore NuGet Packages

VS Code will restore packages automatically. If it does not, open the terminal (Ctrl+`) and run:

```bash
dotnet restore
```

---

## Configuration

### Setting Your API Key

You must provide your Anthropic API key before running. Choose one of the methods below:

#### Method A — Environment Variable (Recommended)

This is the safest method — your key never touches any file.

**macOS / Linux:**
```bash
export ANTHROPIC_API_KEY=sk-ant-your-key-here
```

To make it permanent, add the line above to your ~/.zshrc or ~/.bashrc, then run source ~/.zshrc.

**Windows (Command Prompt):**
```cmd
set ANTHROPIC_API_KEY=sk-ant-your-key-here
```

**Windows (PowerShell):**
```powershell
$env:ANTHROPIC_API_KEY="sk-ant-your-key-here"
```

#### Method B — VS Code Launch Config

Edit .vscode/launch.json and replace YOUR_API_KEY_HERE with your actual key:

```json
"env": {
    "ANTHROPIC_API_KEY": "sk-ant-your-key-here"
}
```

> Warning: Do not commit this file to a public git repository with a real API key inside.

---

## Running the Chatbot

### Option A — Press F5 (Recommended for VS Code)

1. Open the project in VS Code
2. Make sure your API key is configured (see above)
3. Press **F5** (or go to **Run → Start Debugging**)
4. The chatbot starts in the integrated terminal

### Option B — Terminal

```bash
cd path/to/SemanticKernelChatbot
dotnet run
```

### Option C — Build First, Then Run

```bash
dotnet build
dotnet run --no-build
```

You should see the welcome banner:

```
 ╔══════════════════════════════════════════════╗
 ║   🤖  Semantic Kernel Chatbot  (Claude)      ║
 ║   Type 'help' for commands, 'exit' to quit   ║
 ╚══════════════════════════════════════════════╝

You: _
```

---

## Chat Commands

| Command | Action |
|---|---|
| exit | Exit the chatbot |
| quit | Exit the chatbot |
| bye | Exit the chatbot |
| clear or /clear | Wipe the current chat history and start fresh |
| help or /help | Show available commands |

---

## Project Structure

```
SemanticKernelChatbot/
│
├── Program.cs                    ← Entry point: chat loop, streaming, UI
│
├── Plugins/
│   └── UtilityPlugin.cs          ← Built-in tools Claude can call automatically
│                                    (current time, UTC time, calculator)
│
├── .vscode/
│   ├── launch.json               ← F5 debug/run configuration + API key slot
│   ├── tasks.json                ← Build tasks used by the run config
│   └── extensions.json           ← Recommended VS Code extensions list
│
├── SemanticKernelChatbot.csproj  ← .NET project file + NuGet packages
├── .gitignore                    ← Ignores bin/, obj/, .env files
└── README.md                     ← This file
```

### Key Files Explained

**Program.cs**
The main application. It reads the API key, builds the Semantic Kernel with the Anthropic connector, registers plugins, runs the streaming chat loop, and handles commands like clear, help, and exit.

**Plugins/UtilityPlugin.cs**
A sample plugin with functions Claude can invoke automatically when relevant. Each public method decorated with [KernelFunction] becomes a tool available to Claude.

**.vscode/launch.json**
Tells VS Code how to build and run the project when you press F5. Set your ANTHROPIC_API_KEY here under the env section.

---

## How It Works

```
You type a message
        ↓
Message added to ChatHistory (conversation memory)
        ↓
ChatHistory sent to Claude via Semantic Kernel
        ↓
Claude decides: respond directly OR call a plugin function
        ↓
If plugin called → function runs locally → result sent back to Claude
        ↓
Claude streams its final response token by token
        ↓
Full response saved to ChatHistory for next turn
```

### Key Concepts

| Concept | Description |
|---|---|
| Kernel | The central Semantic Kernel object — wires together the LLM, plugins, and services |
| ChatHistory | Stores all messages so Claude has full conversation context |
| IChatCompletionService | The abstraction layer over Claude (or any LLM) |
| KernelFunction | A C# method Claude can automatically detect and call |
| Streaming | Responses print token-by-token in real time |
| Auto Function Calling | Claude decides on its own when to call a plugin vs. answer directly |

---

## Adding Custom Plugins

Open Plugins/UtilityPlugin.cs and add new methods. Claude will automatically discover and use them.

### Example — Weather Plugin

```csharp
[KernelFunction("get_weather")]
[Description("Gets the current weather for a city")]
public async Task<string> GetWeatherAsync(
    [Description("The city name, e.g. 'Oslo' or 'New York'")] string city)
{
    // Replace with a real weather API call
    return $"It is currently 18°C and partly cloudy in {city}.";
}
```

### Example — File Reader Plugin

```csharp
[KernelFunction("read_file")]
[Description("Reads the contents of a text file")]
public string ReadFile(
    [Description("The full path to the file")] string filePath)
{
    if (!File.Exists(filePath))
        return $"File not found: {filePath}";

    return File.ReadAllText(filePath);
}
```

### Rules for Plugin Methods

- Must be public
- Must have [KernelFunction("name")] attribute
- Must have [Description("...")] on the method AND each parameter
- Return type can be string, Task<string>, or any type that serializes to string
- The class must be registered in Program.cs with kernel.Plugins.AddFromType<YourPlugin>()

### Registering a New Plugin Class

If you create a new plugin file (e.g. Plugins/WeatherPlugin.cs), register it in Program.cs:

```csharp
kernel.Plugins.AddFromType<WeatherPlugin>("Weather");
```

---

## Changing the Claude Model

In Program.cs, find this line:

```csharp
.AddAnthropicChatCompletion(
    modelId: "claude-sonnet-4-5",
    apiKey: apiKey)
```

Replace claude-sonnet-4-5 with any supported model:

| Model ID | Description |
|---|---|
| claude-opus-4-5 | Most capable, best for complex tasks |
| claude-sonnet-4-5 | Balanced performance and speed (default) |
| claude-haiku-4-5 | Fastest and most cost-efficient |

---

## Troubleshooting

### ANTHROPIC_API_KEY environment variable is not set

Your API key is missing. Set it before running:

```bash
export ANTHROPIC_API_KEY=sk-ant-your-key-here
dotnet run
```

Or add it to .vscode/launch.json (see Configuration section above).

### dotnet: command not found

The .NET SDK is not installed or not on your PATH.

1. Download .NET 8 from https://dotnet.microsoft.com/download
2. Follow the installer instructions
3. Restart your terminal and try again

### NuGet package restore errors

```bash
dotnet restore --force
```

If that fails, check your internet connection — packages are downloaded from nuget.org.

### Build errors about missing types

Make sure you are using .NET 8:

```bash
dotnet --version   # Should be 8.x.x
```

### F5 does not work in VS Code

Make sure the C# Dev Kit extension is installed and activated. You can also run from the terminal instead:

```bash
dotnet run
```

### Responses are slow or timing out

- Check your network connection
- Try a faster model like claude-haiku-4-5
- Reduce MaxTokens in Program.cs (currently set to 2048)

---

## FAQ

**Q: Does the chatbot remember previous sessions?**
No. Chat history is stored in memory and resets when you exit. To add persistence, save ChatHistory to a JSON file on exit and reload it on startup.

**Q: Can I use a different AI provider?**
Yes. Semantic Kernel supports OpenAI, Azure OpenAI, and others. Replace .AddAnthropicChatCompletion(...) with the appropriate connector.

**Q: How do I see what the plugins are doing?**
Add logging to Program.cs by enabling the kernel logger:
```csharp
builder.Services.AddLogging(l => l.AddConsole().SetMinimumLevel(LogLevel.Debug));
```

**Q: How do I change the system prompt?**
Edit this line in Program.cs:
```csharp
history.AddSystemMessage("Your custom instructions here.");
```

**Q: Can I deploy this as a web app?**
Yes — replace the console loop with an ASP.NET Core controller or minimal API endpoint, and expose the chat service over HTTP.

---

## Resources

- Semantic Kernel Docs: https://learn.microsoft.com/en-us/semantic-kernel/
- Anthropic API Docs: https://docs.anthropic.com
- Claude Models Overview: https://docs.anthropic.com/en/docs/about-claude/models
- Semantic Kernel GitHub: https://github.com/microsoft/semantic-kernel
- NuGet Package: https://www.nuget.org/packages/Microsoft.SemanticKernel
