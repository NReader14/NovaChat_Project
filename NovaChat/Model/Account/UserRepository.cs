using NovaChat.Controllers.Shared;
using NovaChat.Model.Interfaces;

namespace NovaChat.Model.Account;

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

    public Task<string> Read(UserModel data)
    {
        throw new NotImplementedException();
    }
}