using NovaChat.Model.Account;
using NovaChat.Views.Components.Elements;

namespace NovaChat.Controllers.Account;

public class UserController
{
    private UserModel _model;
    private UserRepository _repository;
    private UserDialogView _view;

    public UserController(UserModel model, UserRepository repository, UserDialogView view)
    {
        _model = model;
        _repository = repository;
        _view = view;
    }

    public void ChangeName(string name)
    {
        throw new Exception();
    }

    public void ChangeDob(DateTime dob)
    {
        throw new Exception();
    }
    
    public void ChangeAddress(string address)
    {
        throw new Exception();
    }
}