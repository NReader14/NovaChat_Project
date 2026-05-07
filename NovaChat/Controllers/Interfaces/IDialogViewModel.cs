// Author: Connor Hay
namespace NovaChat.Controllers.Interfaces;

public interface IDialogViewModel : IViewModel
{
    public bool IsOpen { get; }
    public void OpenDialog();
}