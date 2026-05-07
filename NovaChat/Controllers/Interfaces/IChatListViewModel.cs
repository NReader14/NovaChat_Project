// Author: Connor Hay
using Microsoft.AspNetCore.Components.Forms;
using NovaChat.Model.Chat;

namespace NovaChat.Controllers.Interfaces;

public interface IChatListViewModel : IViewModel
{
    public List<ChatModel> Chats { get; }
    public Task ImportChat(IBrowserFile file);
    public Task NewChat(string chatName);
    public Task LoadList();
}