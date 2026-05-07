// Author: Connor Hay
using NovaChat.Controllers.Account;
using NovaChat.Controllers.Interfaces;
using NovaChat.Model.Account;
using NovaChat.Model.Interfaces;

namespace NovaChat.Fakes;

public class FakeUserDialogViewModel : IUserDialogViewModel
{
    // Holds whether the dialog is open or closed
    public bool IsOpen { get; private set; }
    public UserModel Model => new UserModel("", "", DateTime.Now, "");

    // Submits the user details and closes dialog UI
    public void SubmitDetails()
    {
        Console.WriteLine("Details submitted");
        IsOpen = false;
        OnStateChanged?.Invoke();
    }

    // Opens the dialog UI
    public void OpenDialog()
    {
        IsOpen = !IsOpen;
        OnStateChanged?.Invoke();
    }

    // For notifying the UI layer to refresh the View
    public event Action? OnStateChanged;
}