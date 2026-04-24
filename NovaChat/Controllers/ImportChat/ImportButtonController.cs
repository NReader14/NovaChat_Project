using NovaChat.Model.Dialog;
using NovaChat.Views.ImportChat;

namespace NovaChat.Controllers.ImportChat;

public class ImportButtonController
{
    private DialogRepository _repository;
    private ImportButtonView _view;

    public ImportButtonController(DialogRepository repository, ImportButtonView view)
    {
        _repository = repository;
        _view = view;
    }

    public async Task ImportChat()
    {
        throw new NotImplementedException();
    }
}