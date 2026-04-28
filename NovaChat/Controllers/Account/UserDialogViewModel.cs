using NovaChat.Controllers.Interfaces;
using NovaChat.Model.Account;
using NovaChat.Model.Interfaces;
using NovaChat.Views.Components.Elements;

namespace NovaChat.Controllers.Account;

public class UserDialogViewModel : IUserDialogViewModel
{
    private IUpdateService<UserModel> _updateService;
    private UserModel _model;

    public event Action? OnStateChanged;
    
    public UserModel Model
    {
        get => _model;
        private set => _model = value;
    }
    
    public bool IsOpen { get; private set; }

    // public UserDialogViewModel(IUpdateService<UserModel> updateService, IReadService<string, UserModel> readService)
    // {
    //     _readService = readService;
    //     _updateService = updateService;
    //     
    //     _model = new UserModel(
    //         name: "",
    //         email: "",
    //         address: "",
    //         dob: DateTime.Now.Subtract(TimeSpan.FromDays(366 * 18))
    //     );
    // }
    
    public UserDialogViewModel(IUpdateService<UserModel> updateService, UserModel user)
    {
        _updateService = updateService;
        _model = user;
    }

    // public void ChangeName(string name)
    // {
    //     throw new Exception();
    // }
    //
    // public void ChangeDob(DateTime dob)
    // {
    //     throw new Exception();
    // }
    //
    // public void ChangeAddress(string address)
    // {
    //     throw new Exception();
    // }

    public void OpenDialog()
    {
        IsOpen = true;
        OnStateChanged?.Invoke();
    }
    
    public void SubmitDetails()
    {
        IsOpen = false;
        OnStateChanged?.Invoke();
    }
}
