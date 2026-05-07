// Author: Connor Hay
using NovaChat.Model.Account;

namespace NovaChat.Fakes;

public class FakeUserModel : UserModel
{
    public FakeUserModel() : base("John Wick", "The Continental", new DateTime(1964, 9, 2), "j.wick2@tgmail.com")
    {
        
    }
}