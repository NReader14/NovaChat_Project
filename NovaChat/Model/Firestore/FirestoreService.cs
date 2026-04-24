using NovaChat.Model.Interfaces;

namespace NovaChat.Model.Firestore;

public class FirestoreService : IUpdateService<Dictionary<string, object>>, IInsertService<Dictionary<string, object>>, IReadService<string, Dictionary<string, object>>
{
    public Task Update(Dictionary<string, object> input)
    {
        throw new NotImplementedException();
    }

    public Task Insert(Dictionary<string, object> input)
    {
        throw new NotImplementedException();
    }

    public Task<Dictionary<string, object>> Read(string input)
    {
        throw new NotImplementedException();
    }
}