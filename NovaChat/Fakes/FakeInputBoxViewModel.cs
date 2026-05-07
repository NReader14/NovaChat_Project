// Author: Connor Hay
using NovaChat.Controllers.Interfaces;

namespace NovaChat.Fakes;

public class FakeInputBoxViewModel : IInputBoxViewModel
{
    public event Action? OnStateChanged;
    public string Text { get => _text; set => _text = value; }
    public async Task Submit()
    {
        Console.WriteLine($"Submitted: {Text}");
    }

    private string _text = "";
}