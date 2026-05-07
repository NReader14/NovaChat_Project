// Author: Connor Hay
using NovaChat.Controllers.Interfaces;
using NovaChat.Model.Interfaces;

namespace NovaChat.Model.Account;

// Repository for the User data
public class UserRepository : IUpdateService<UserModel>, IReadService<string, UserModel>
{
    private IConverter<UserModel, Dictionary<string, object>> _converter;

    public UserRepository(IConverter<UserModel, Dictionary<string, object>> converter)
    {
        _converter = converter;
    }

    public async Task Update(UserModel model)
    {
        throw new NotImplementedException();
    }

    public async Task<UserModel> Read(string id)
    {
        throw new NotImplementedException();
    }
}