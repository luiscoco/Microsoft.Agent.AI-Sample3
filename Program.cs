using Azure.AI.OpenAI;
using Azure.Identity;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenAI;
using System;
using System.Threading;
using System.Threading.Tasks;

var endpoint = new Uri("https://myaiserviceluiscoco.openai.azure.com/");
var credential = new AzureCliCredential();

var chat = new AzureOpenAIClient(endpoint, credential)
    .GetChatClient(deploymentName: "gpt-4o-mini");

AIAgent agent = chat.CreateAIAgent(
    instructions: "You are good at telling jokes.",
    name: "Joker"
);

// --- Streaming execution ---
Console.WriteLine("Streaming response:\n");

await foreach (var update in agent.RunStreamingAsync("Tell me a joke about a god."))
{
    // Prefer update.Text if available; fall back to ToString() otherwise.
    var piece = update?.Text ?? update?.ToString() ?? string.Empty;

    // Write as a continuous stream (no extra newlines per token).
    Console.Write(piece);
}

// Ensure the final line ends nicely.
Console.WriteLine();

