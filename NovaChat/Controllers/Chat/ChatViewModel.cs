// Author: Connor Hay

using NovaChat.Controllers.Interfaces;
using NovaChat.Model.Chat;
using NovaChat.Model.Dialog;
using NovaChat.Model.Interfaces;

namespace NovaChat.Controllers.Chat;

// View Model for the Chat Window
public class ChatViewModel: IChatViewModel
{
    private IAIService _aiService;
    private List<DialogModel> _dialogs;
    private string _chatName;

    public ChatViewModel(IAIService aiService)
    {
        _aiService = aiService;
        _dialogs = [];
        _chatName = string.Empty;
    }

    // Holds the chat information for the Chat UI
    public List<DialogModel> Dialogs
    {
        get => _dialogs;
    }

    // Holds the name of each chat
    public string ChatName
    {
        get => _chatName;
    }

    // Loads the chat information
    public async Task LoadDialogs(ChatModel chat)
    {
        _dialogs = chat.Dialogs;
        _chatName = chat.Name;
        OnStateChanged?.Invoke();
        
    }

    // Sends the prompt to the AI Service and updates both prompt & response to UI
    public async Task SendPrompt(string prompt)
    {
        string aiResponse = await _aiService.SendPrompt(prompt);
        _dialogs.Add(new DialogModel(prompt, aiResponse));
        OnStateChanged?.Invoke();
    }

    // For notifying the UI layer to refresh the View
    public event Action? OnStateChanged;
}