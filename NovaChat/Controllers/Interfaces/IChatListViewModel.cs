namespace NovaChat.Controllers.Interfaces;

public interface IChatListViewModel : IViewModel
{
    public List<string> Chats { get; set; }
    public Task ImportChat();
}