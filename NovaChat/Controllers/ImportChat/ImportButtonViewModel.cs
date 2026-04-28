using NovaChat.Controllers.Interfaces;
using NovaChat.Model.Dialog;
using NovaChat.Model.Interfaces;

namespace NovaChat.Controllers.ImportChat;

public class ImportButtonViewModel : IImportViewModel
{
    private IInsertService<DialogModel> _repository;

    public ImportButtonViewModel(IInsertService<DialogModel> repository)
    {
        _repository = repository;
    }

    public async Task ImportChat()
    {
        throw new NotImplementedException();
    }

    public event Action? OnStateChanged;
}