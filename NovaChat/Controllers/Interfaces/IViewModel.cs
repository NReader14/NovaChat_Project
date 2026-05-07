// Author: Connor Hay
namespace NovaChat.Controllers.Interfaces;

public interface IViewModel
{
    public event Action? OnStateChanged;
}