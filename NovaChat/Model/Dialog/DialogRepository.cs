using NovaChat.Controllers.Interfaces;
using NovaChat.Model.Firestore;
using NovaChat.Model.Interfaces;

namespace NovaChat.Model.Dialog;

public class DialogRepository : IInsertService<DialogModel>
{
    private IConverter<DialogModel, Dictionary<string, object>> _converter;

    private IInsertService<DialogModel> _service;

    public DialogRepository(IConverter<DialogModel, Dictionary<string, object>> converter, IInsertService<DialogModel> service)
    {
        _converter = converter;
        _service = service;
    }

    public async Task Insert(DialogModel input)
    {
        throw new NotImplementedException();
    }
}