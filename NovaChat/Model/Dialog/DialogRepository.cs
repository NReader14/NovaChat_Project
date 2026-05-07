using NovaChat.Controllers.Interfaces;
using NovaChat.Model.Firestore;
using NovaChat.Model.Interfaces;

namespace NovaChat.Model.Dialog;

// Repository class for Dialog data
public class DialogRepository : IInsertService<DialogModel>, IReadService<string, DialogModel>
{
    private IConverter<DialogModel, Dictionary<string, object>> _converter;

    private IInsertService<Dictionary<string, object>> _service;

    public DialogRepository(IConverter<DialogModel, Dictionary<string, object>> converter, IInsertService<Dictionary<string, object>> service)
    {
        _converter = converter;
        _service = service;
    }

    // Insert Dialog data
    public async Task Insert(DialogModel input)
    {
        Dictionary<string, object> dictData = _converter.Convert(input);
        await _service.Insert(dictData);
    }

    // Read Dialog data
    public Task<DialogModel> Read(string input)
    {
        throw new NotImplementedException();
    }
}