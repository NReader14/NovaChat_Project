using NovaChat.Controllers.Account;
using NovaChat.Controllers.Interfaces;
using NovaChat.Model.Account;
using NovaChat.Model.Interfaces;

namespace NovaChat.Fakes;

public class FakeUserDialogViewModel : IUserDialogViewModel
{
    public bool IsOpen { get; private set; }
    public UserModel Model => new UserModel("", "", DateTime.Now, "");

    public void SubmitDetails()
    {
        Console.WriteLine("Details submitted");
        IsOpen = false;
        OnStateChanged?.Invoke();
    }

    public void OpenDialog()
    {
        IsOpen = !IsOpen;
        OnStateChanged?.Invoke();
    }

    public event Action? OnStateChanged;
}