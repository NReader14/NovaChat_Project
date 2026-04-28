using NovaChat.Model.Chat;
using NovaChat.Model.Dialog;

namespace NovaChat.Controllers.Interfaces;

public interface IChatViewModel : IViewModel
{
    public List<DialogModel> Dialogs { get; }

    public Task LoadDialogs(ChatModel chat);
}