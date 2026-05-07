// Author: Connor Hay
namespace NovaChat.Model.Interfaces;

public interface IAuthLoginService
{
    public Task Login(string username, string password);
}