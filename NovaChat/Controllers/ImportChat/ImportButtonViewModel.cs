// Author: Connor Hay
using Microsoft.AspNetCore.Components.Forms;
using NovaChat.Controllers.Interfaces;
using NovaChat.Model.Dialog;
using NovaChat.Model.Interfaces;

namespace NovaChat.Controllers.ImportChat;

// ViewModel for importing chat files
public class ImportButtonViewModel : IImportViewModel
{
    private IInsertService<DialogModel> _repository;

    public ImportButtonViewModel(IInsertService<DialogModel> repository)
    {
        _repository = repository;
    }

    // For notifying the UI layer to refresh the View
    public event Action? OnStateChanged;
    
    // Imports the chat from a selected file
    public Task ImportChat(IBrowserFile file)
    {
        throw new NotImplementedException();
    }
}