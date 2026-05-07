// Author: Connor Hay
using Microsoft.AspNetCore.Components.Forms;
using NovaChat.Controllers.Interfaces;

namespace NovaChat.Fakes;

public class FakeImportViewModel : IImportViewModel
{
    public event Action? OnStateChanged;
    public async Task ImportChat(IBrowserFile file)
    {
        Console.WriteLine("ImportChat Clicked");
    }
}