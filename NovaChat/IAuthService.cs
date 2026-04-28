using System.Threading.Tasks;
namespace NovaChat
{
    //bool task that returns true if the registration was successful
    public interface IAuthService
    {
        Task<bool> Register(string email, string password);
    }
}
