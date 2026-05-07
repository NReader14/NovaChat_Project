using NovaChat.Controllers.Interfaces;
using NovaChat.Model.Auth;

namespace NovaChat.Controllers.Login
{
    public class LoginController : ILoginController
    {
        //private readonly FirebaseAuthService _authService;
        //public LoginController(FirebaseAuthService firebaseAuthService) { 
        //    _authService = firebaseAuthService;
        //}

        public bool Login(string username, string password)
        {
            if (username == "admin" && password == "T£!mW0rc")
                return true;

            return false;
        


        /*
        try
        {
            _authService.Login(username, password);
        }
        catch (UnauthorizedAccessException)
        {
            Console.WriteLine("Login Error");
        }
        */
    }
    }
}
