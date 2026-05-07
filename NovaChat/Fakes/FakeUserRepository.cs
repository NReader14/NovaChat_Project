// Author: Connor Hay
using NovaChat.Controllers.Interfaces;
using NovaChat.Model.Account;
using NovaChat.Model.Interfaces;

namespace NovaChat.Fakes;

// Fakes the User Repository
public class FakeUserRepository : IUpdateService<UserModel>
{
    private UserModel _user = new UserModel("John Wick", "The Continental", new DateTime(1964, 9, 2), "john.wick2@tmail.com");
    public async Task Update(UserModel input)
    {
        _user = input;
    }
}