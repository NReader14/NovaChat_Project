using NovaChat.Controllers.Shared;
using NovaChat.Model.Firestore;
using NovaChat.Model.Interfaces;

namespace NovaChat.Model.Dialog;

public class DialogRepository : IInsertService<DialogModel>
{
    private IConverter<DialogModel, Dictionary<string, object>> _converter;

    private FirestoreService _service;

    public DialogRepository(IConverter<DialogModel, Dictionary<string, object>> converter, FirestoreService service)
    {
        _converter = converter;
        _service = service;
    }

    public async Task Insert(DialogModel input)
    {
        throw new NotImplementedException();
    }
}