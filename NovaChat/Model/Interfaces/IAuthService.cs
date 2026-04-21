namespace NovaChat.Model.Interfaces
{
    public interface IAuthService
    {
        public Task<string> resetPassword(string password);
    }
}
