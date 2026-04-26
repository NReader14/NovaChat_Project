using NovaChat.Controllers.Interfaces;
using NovaChat.Model.Account;

namespace NovaChat.Fakes;

public class FakeUserRepository : UserRepository
{
    public FakeUserRepository(IConverter<UserModel, Dictionary<string, object>> converter) : base(converter)
    {
    }
}