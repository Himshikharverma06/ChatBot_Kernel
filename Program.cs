using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using Microsoft.SemanticKernel.Connectors.Anthropic;
using SemanticKernelChatbot.Plugins;

Console.OutputEncoding = System.Text.Encoding.UTF8;

// ── API Key ──────────────────────────────────────────────────────────────────
var apiKey = Environment.GetEnvironmentVariable("ANTHROPIC_API_KEY");
if (string.IsNullOrWhiteSpace(apiKey))
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("❌  ANTHROPIC_API_KEY environment variable is not set.");
    Console.WriteLine("    Set it and restart: export ANTHROPIC_API_KEY=sk-ant-...");
    Console.ResetColor();
    return;
}

// ── Kernel ────────────────────────────────────────────────────────────────────
var kernel = Kernel.CreateBuilder()
    .AddAnthropicChatCompletion(
        modelId: "claude-sonnet-4-5",
        apiKey: apiKey)
    .Build();

kernel.Plugins.AddFromType<UtilityPlugin>("Utilities");

// ── Chat service & history ────────────────────────────────────────────────────
var chat = kernel.GetRequiredService<IChatCompletionService>();
var history = new ChatHistory();
history.AddSystemMessage(
    "You are a helpful, concise assistant. " +
    "You have access to utility tools like getting the current time and date. " +
    "Use them when appropriate.");

// ── Execution settings (auto function calling) ────────────────────────────────
var settings = new AnthropicPromptExecutionSettings
{
    MaxTokens = 2048,
    ToolCallBehavior = AnthropicToolCallBehavior.AutoInvokeKernelFunctions
};

// ── UI ────────────────────────────────────────────────────────────────────────
PrintBanner();

while (true)
{
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.Write("You: ");
    Console.ResetColor();

    var input = Console.ReadLine()?.Trim();

    if (string.IsNullOrEmpty(input)) continue;

    switch (input.ToLower())
    {
        case "exit":
        case "quit":
        case "bye":
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("👋  Goodbye!");
            Console.ResetColor();
            return;

        case "clear":
        case "/clear":
            history.Clear();
            history.AddSystemMessage("You are a helpful, concise assistant.");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("🗑️  Chat history cleared.\n");
            Console.ResetColor();
            continue;

        case "help":
        case "/help":
            PrintHelp();
            continue;
    }

    history.AddUserMessage(input);

    Console.ForegroundColor = ConsoleColor.Green;
    Console.Write("Assistant: ");
    Console.ResetColor();

    var response = new System.Text.StringBuilder();
    try
    {
        await foreach (var chunk in chat.GetStreamingChatMessageContentsAsync(
            history, settings, kernel))
        {
            Console.Write(chunk.Content);
            response.Append(chunk.Content);
        }
    }
    catch (Exception ex)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"\n❌  Error: {ex.Message}");
        Console.ResetColor();
        history.RemoveAt(history.Count - 1); // remove the failed user message
        continue;
    }

    Console.WriteLine("\n");
    history.AddAssistantMessage(response.ToString());
}

static void PrintBanner()
{
    Console.ForegroundColor = ConsoleColor.Magenta;
    Console.WriteLine(@"
 ╔══════════════════════════════════════════════╗
 ║   🤖  Semantic Kernel Chatbot  (Claude)      ║
 ║   Type 'help' for commands, 'exit' to quit   ║
 ╚══════════════════════════════════════════════╝
");
    Console.ResetColor();
}

static void PrintHelp()
{
    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.WriteLine("""

  Commands:
    exit / quit / bye  →  Exit the chatbot
    clear / /clear     →  Clear chat history
    help  / /help      →  Show this message

  Tips:
    • Ask "What time is it?" to test the plugin
    • Ask "What day is today?" to test the plugin
    • The bot remembers context within a session

""");
    Console.ResetColor();
}
