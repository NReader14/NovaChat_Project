// Author: Connor Hay
using Google.Cloud.Firestore;
using NovaChat.Model.Interfaces;

namespace NovaChat.Model.Firestore;

// Class for direct communication with the Firebase Firestore API
public class FirestoreService : IUpdateService<Dictionary<string, object>>, IInsertService<Dictionary<string, object>>, IReadService<string, Dictionary<string, object>>
{
    private FirestoreDb _service;
    
    public FirestoreService(FirestoreDb service)
    {
        _service = service;
    }
    
    // Updates Firestore data
    public Task Update(Dictionary<string, object> input)
    {
        throw new NotImplementedException();
    }

    // Inserts Firestore data
    public Task Insert(Dictionary<string, object> input)
    {
        throw new NotImplementedException();
    }

    // Reads Firestore data
    public Task<Dictionary<string, object>> Read(string input)
    {
        throw new NotImplementedException();
    }
}