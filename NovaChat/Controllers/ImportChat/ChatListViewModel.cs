// Author: Connor Hay

using Microsoft.AspNetCore.Components.Forms;
using NovaChat.Controllers.Interfaces;
using NovaChat.Model.Chat;
using NovaChat.Model.Dialog;
using NovaChat.Model.Interfaces;

namespace NovaChat.Controllers.ImportChat;

// View Model for the list of available chats on the Navigation Bar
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

    // For notifying the UI layer to refresh the View
    public event Action? OnStateChanged;

    // Holds the available chats to select from
    public List<ChatModel> Chats { get => _chats; private set => _chats = value; }

    // Imports from JSON file to chat list
    public async Task ImportChat(IBrowserFile file)
    {
        Stream fileStream = file.OpenReadStream();
        string content;
        using (StreamReader reader = new StreamReader(fileStream))
        {
            content = await reader.ReadToEndAsync();
        }

        ChatModel convertedModel = _converter.Convert(content);
        _chats.Add(convertedModel);
        OnStateChanged?.Invoke();
    }

    // Creates a new chat window
    public async Task NewChat(string chatName)
    {
        _chats.Add(new ChatModel([], chatName));
        OnStateChanged?.Invoke();
    }

    // Loads the list of chats from the repository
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