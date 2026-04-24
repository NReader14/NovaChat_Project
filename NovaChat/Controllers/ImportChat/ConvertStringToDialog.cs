using NovaChat.Controllers.Shared;
using NovaChat.Model.Dialog;

namespace NovaChat.Controllers.ImportChat;

public class ConvertStringToDialog : IConverter<string, DialogModel>
{
    public DialogModel Convert(string source)
    {
        throw new NotImplementedException();
    }
} 