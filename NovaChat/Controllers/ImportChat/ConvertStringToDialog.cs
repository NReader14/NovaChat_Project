// Author: Connor Hay

using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using NovaChat.Controllers.Interfaces;
using NovaChat.Model.Dialog;

namespace NovaChat.Controllers.ImportChat;

// Converts string data to a DialogModel
public class ConvertStringToDialog : IConverter<string, DialogModel>
{
    public DialogModel Convert(string source)
    {
        return JsonConvert.DeserializeObject<DialogModel>(source) ?? throw new InvalidOperationException();
    }
} 