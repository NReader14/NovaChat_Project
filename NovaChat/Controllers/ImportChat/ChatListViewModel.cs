using Microsoft.AspNetCore.Components.Forms;
using NovaChat.Controllers.Interfaces;
using NovaChat.Model.Chat;
using NovaChat.Model.Dialog;
using NovaChat.Model.Interfaces;

namespace NovaChat.Controllers.ImportChat;

public class ChatListViewModel : IChatListViewModel 
{
    private IInsertService<ChatModel> _inserter;
    private IReadAllService<ChatModel> _reader;
    private IConverter<string, ChatModel> _converter;

    private List<ChatModel> _chats = [];

    public ChatListViewModel(IInsertService<ChatModel> inserter, IReadAllService<ChatModel> reader, IConverter<string, ChatModel> converter)
    {
        _inserter = inserter;
        _reader = reader;
        _converter = converter;
        _ = LoadList();
    }

    public event Action? OnStateChanged;

    public List<ChatModel> Chats { get => _chats; private set => _chats = value; }

    public async Task ImportChat(IBrowserFile file)
    {
        Stream fileStream = file.OpenReadStream();
        // fileStream.Seek(0, SeekOrigin.Begin);
        string content;
        using (StreamReader reader = new StreamReader(fileStream))
        {
            content = await reader.ReadToEndAsync();
        }

        ChatModel convertedModel = _converter.Convert(content);
        _chats.Add(convertedModel);
        OnStateChanged?.Invoke();
    }

    public async Task NewChat(string chatName)
    {
        _chats.Add(new ChatModel([], chatName));
        OnStateChanged?.Invoke();
    }

    public async Task LoadList()
    {
        List<ChatModel> i = await _reader.ReadAll();
        foreach (ChatModel chat in i)
        {
            _chats.Add(chat);
            OnStateChanged?.Invoke();
        }
    }
}