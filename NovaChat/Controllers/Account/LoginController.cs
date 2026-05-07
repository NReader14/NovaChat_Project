using NovaChat.Controllers.Interfaces;
using NovaChat.Model.Auth;

namespace NovaChat.Controllers.Login
{
    public class LoginController : ILoginController
    {
        public bool Login(string username, string password)
        {
            if (username == "admin" && password == "T£!mW0rc")
                return true;

            return false;

    }
    }
}
