using Google.Cloud.Firestore;
using NovaChat.Model.Interfaces;

namespace NovaChat.Model.Firestore;

public class FirestoreService : IUpdateService<Dictionary<string, object>>, IInsertService<Dictionary<string, object>>, IReadService<string, Dictionary<string, object>>
{
    private FirestoreDb _service;
    
    public FirestoreService(FirestoreDb service)
    {
        _service = service;
    }
    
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