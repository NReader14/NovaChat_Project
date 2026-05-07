// Author: Connor Hay
namespace NovaChat.Controllers.Interfaces;

public interface IInputBoxViewModel : IViewModel
{
    public string Text { get; set; }
    public Task Submit();
    
}