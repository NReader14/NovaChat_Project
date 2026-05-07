// Author: Connor Hay

using NovaChat.Controllers.Interfaces;
using NovaChat.Model.Account;
using NovaChat.Model.Interfaces;
using NovaChat.Views.Components.Elements;

namespace NovaChat.Controllers.Account;

// View Model for the User Information Dialog
public class UserDialogViewModel : IUserDialogViewModel
{
    // For updating to a User Repository
    private IUpdateService<UserModel> _updateService;
    private UserModel _model;

    // For notifying the UI layer to refresh the view
    public event Action? OnStateChanged;
    
    public UserModel Model
    {
        get => _model;
        private set => _model = value;
    }
    
    // Whether the Dialog UI opens or closes
    public bool IsOpen { get; private set; }

    public UserDialogViewModel(IUpdateService<UserModel> updateService, UserModel user)
    {
        _updateService = updateService;
        _model = user;
    }

    // Opens Dialog UI
    public void OpenDialog()
    {
        IsOpen = true;
        OnStateChanged?.Invoke();
    }
    
    // Closes upon data submission
    public void SubmitDetails()
    {
        IsOpen = false;
        OnStateChanged?.Invoke();
    }
}
