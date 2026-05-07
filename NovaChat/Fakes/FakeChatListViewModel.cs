// Author: Connor Hay
using Microsoft.AspNetCore.Components.Forms;
using NovaChat.Controllers.Interfaces;
using NovaChat.Model.Chat;

namespace NovaChat.Fakes;

public class FakeChatListViewModel : IChatListViewModel
{
    // For notifying the UI layer to refresh the View
    public event Action? OnStateChanged;

    // Holds the list of available chats to choose from
    public List<ChatModel> Chats { get; set; } =
    [
        new ChatModel([], "Cooked Niraj Recipes"),
        new ChatModel([], "Nathan's love for Minecraft"),
        new ChatModel([], "Rubber Duck Zoe"),
    ];

    // Imports a chat into the chat list
    public async Task ImportChat(IBrowserFile file)
    {
        Console.WriteLine("Importing chat...");
        Chats.Add(new ChatModel([], "Connor Chameleon"));
        OnStateChanged?.Invoke();
    }

    // Creates a new chat
    public async Task NewChat(string chatName)
    {
        Console.WriteLine($"NewChat: {chatName}");
        Chats.Add(new ChatModel([], chatName));
        OnStateChanged?.Invoke();
    }

    public async Task LoadList()
    {
        
    }
}