// Author Zoe Gough 
namespace NovaChat.Model.Interfaces
{
    public interface IAuthResetPasswordService
    {
        public Task ResetPassword(string email);
    }
}
