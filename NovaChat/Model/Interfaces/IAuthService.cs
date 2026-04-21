namespace NovaChat.Model.Interfaces
{
    public interface IAuthService
    {
        public Task<string> resetPassword(string password);
        public Task login(string email, string password);
    }
}
