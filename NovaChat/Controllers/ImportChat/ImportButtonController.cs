using NovaChat.Model.Dialog;
using NovaChat.Model.Interfaces;

namespace NovaChat.Controllers.ImportChat;

public class ImportButtonController
{
    private IInsertService<DialogModel> _repository;

    public ImportButtonController(IInsertService<DialogModel> repository)
    {
        _repository = repository;
    }

    public async Task ImportChat()
    {
        throw new NotImplementedException();
    }
}