using NovaChat.Controllers.Interfaces;
using NovaChat.Model.Account;
using NovaChat.Model.Interfaces;
using NovaChat.Views.Components.Elements;

namespace NovaChat.Controllers.Account;

public class UserDialogViewModel : IUserDialogViewModel
{
    private IUpdateService<UserModel> _repository;
    private UserModel _model;

    public event Action? OnStateChanged;
    
    public UserModel Model
    {
        get => _model;
        private set => _model = value;
    }
    
    public bool IsOpen { get; private set; }

    public UserDialogViewModel(IUpdateService<UserModel> repository)
    {
        _repository = repository;
        _model = new UserModel(
            name: "",
            email: "",
            address: "",
            dob: DateTime.Now.Subtract(TimeSpan.FromDays(366 * 18))
        );
    }
    
    public UserDialogViewModel(IUpdateService<UserModel> repository, UserModel user)
    {
        _repository = repository;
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
        throw new NotImplementedException();
    }
}
