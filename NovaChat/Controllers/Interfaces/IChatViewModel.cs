// Author: Connor Hay
using NovaChat.Model.Chat;
using NovaChat.Model.Dialog;

namespace NovaChat.Controllers.Interfaces;

public interface IChatViewModel : IViewModel
{
    public List<DialogModel> Dialogs { get; }
    
    public string ChatName { get; }

    public Task LoadDialogs(ChatModel chat);

    public Task SendPrompt(string prompt);
}