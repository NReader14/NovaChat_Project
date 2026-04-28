using NovaChat.Controllers.Interfaces;
using NovaChat.Model.Dialog;

namespace NovaChat.Controllers.ImportChat;

public class ConvertDialogToDict : IConverter<DialogModel, Dictionary<string, object>>
{
    public Dictionary<string, object> Convert(DialogModel source)
    {
        throw new NotImplementedException();
    }
}