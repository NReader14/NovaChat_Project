// Author: Connor Hay
using NovaChat.Model.Dialog;

namespace NovaChat.Model.Chat;

// Model class for Chat data
public class ChatModel
{
    private string _name;
    private List<DialogModel> _dialogs;

    public List<DialogModel> Dialogs
    {
        get => _dialogs;
        private set => _dialogs = value;
    }

    public string Name
    {
        get => _name;
        private set => _name = value;
    }

    public ChatModel(List<DialogModel> dialogs, string name)
    {
        _dialogs = dialogs;
        _name = name;
    }
}