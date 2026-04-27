using NovaChat.Controllers.Interfaces;

namespace NovaChat.Fakes;

public class FakeImportViewModel : IImportViewModel
{
    public event Action? OnStateChanged;
    public async Task ImportChat()
    {
        Console.WriteLine("ImportChat Clicked");
    }
}