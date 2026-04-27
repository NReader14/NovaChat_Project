using NovaChat.Controllers.Interfaces;

namespace NovaChat.Fakes;

public class FakeChatListViewModel : IChatListViewModel
{
    public event Action? OnStateChanged;

    public List<string> Chats { get; set; } =
        ["Cooked Niraj Recipes", "Nathan's love for Minecraft", "Rubber Duck Zoe"];
    public async Task ImportChat()
    {
        Console.WriteLine("Importing chat...");
        Chats.Add("Connor Chameleon");
        OnStateChanged?.Invoke();
    }
}