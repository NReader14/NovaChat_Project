using NovaChat.Controllers.Interfaces;

namespace NovaChat.Controllers.Login
{
    public class LoginController : ILoginController
    {
        public void Login(string username, string password)
        {
            //Faked Login
            Console.WriteLine("Login called");
        }
    }
}
