// Author: Connor Hay
namespace NovaChat.Model.Interfaces;

public interface IAuthRegisterService
{
    public Task Register(string username, string password);
}