using NovaChat.Controllers.Interfaces;
using NovaChat.Model.Account;

namespace NovaChat.Controllers.Account;

public class ConvertUserModelToDict : IConverter<UserModel, Dictionary<string, object>>
{
    public Dictionary<string, object> Convert(UserModel source)
    {
        throw new NotImplementedException();
    }
}