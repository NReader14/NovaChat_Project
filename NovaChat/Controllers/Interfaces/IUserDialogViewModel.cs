// Author: Connor Hay
using NovaChat.Model.Account;

namespace NovaChat.Controllers.Interfaces;

public interface IUserDialogViewModel : IDialogViewModel
{
    public UserModel Model
    {
        get;
    }
    public void SubmitDetails();


}