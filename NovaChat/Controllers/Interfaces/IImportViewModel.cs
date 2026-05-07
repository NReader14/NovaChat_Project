// Author: Connor Hay
using Microsoft.AspNetCore.Components.Forms;

namespace NovaChat.Controllers.Interfaces;

public interface IImportViewModel : IViewModel
{
    public Task ImportChat(IBrowserFile file);
}