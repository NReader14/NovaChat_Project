namespace NovaChat.Controllers.Interfaces;

public interface IImportViewModel : IViewModel
{
    public Task ImportChat();
}