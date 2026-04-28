using NovaChat.Controllers.Interfaces;
using NovaChat.Model.Chat;
using NovaChat.Model.Dialog;
using NovaChat.Model.Interfaces;

namespace NovaChat.Controllers.Chat;

public class ChatViewModel: IChatViewModel
{
    private List<DialogModel> _dialogs;

    public ChatViewModel()
    {
        _dialogs = [];
    }

    public List<DialogModel> Dialogs
    {
        get => _dialogs;
    }
    public async Task LoadDialogs(ChatModel chat)
    {
        _dialogs = chat.Dialogs;
        OnStateChanged?.Invoke();
        
    }

    public event Action? OnStateChanged;
}