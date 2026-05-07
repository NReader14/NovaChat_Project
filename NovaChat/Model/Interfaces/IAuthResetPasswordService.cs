// Author Zoe Gough 
namespace NovaChat.Model.Interfaces
{
    public interface IAuthResetPasswordService // Interface for authentication service that defines a method for resetting a user's password
    {
        public Task ResetPassword(string email); // Method to reset a user's password by sending a reset password link to the provided email address
    }
}
