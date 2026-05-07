// Author: Connor Hay

using NovaChat.Controllers.Interfaces;
using NovaChat.Model.Dialog;

namespace NovaChat.Controllers.ImportChat;

// Converts a DialogModel to a Dictionary
public class ConvertDialogToDict : IConverter<DialogModel, Dictionary<string, object>>
{
    public Dictionary<string, object> Convert(DialogModel source)
    {
        return new Dictionary<string, object>()
        {
            { "prompt", source.Prompt },
            { "response", source.Response },
        };
    }
}