// Author: Connor Hay

using Newtonsoft.Json;
using NovaChat.Controllers.Interfaces;
using NovaChat.Model.Chat;
using NovaChat.Model.Dialog;

namespace NovaChat.Controllers.ImportChat;

// Converts the string content of an exported file to ChatModel
public class ConvertExportToChat : IConverter<string, ChatModel>
{
    public ChatModel Convert(string source)
    {
        ChatModel jsonConvert = JsonConvert.DeserializeObject<ChatModel>(source) ?? throw new InvalidOperationException();
        return new ChatModel(jsonConvert.Dialogs, jsonConvert.Name == null ? DateTime.Now.ToShortDateString() + " " + DateTime.Now.ToLongTimeString() : jsonConvert.Name);
    }
}