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

    public List<DialogModel> Dialogs
    {
        get => _dialogs;
    }

    public string ChatName
    {
        get => _chatName;
    }

    public async Task LoadDialogs(ChatModel chat)
    {
        _dialogs = chat.Dialogs;
        _chatName = chat.Name;
        OnStateChanged?.Invoke();
        
    }

    public async Task SendPrompt(string prompt)
    {
        string aiResponse = await _aiService.SendPrompt(prompt);
        _dialogs.Add(new DialogModel(prompt, aiResponse));
        OnStateChanged?.Invoke();
    }

    public event Action? OnStateChanged;
}