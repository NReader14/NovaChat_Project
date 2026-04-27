namespace NovaChat.Model.Interfaces
{
    public interface IFileRepository
    {
                void Save(Newtonsoft.Json.Linq.JObject jsonDialogue);
    }
}
