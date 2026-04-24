namespace NovaChat.Model.Interfaces
{
    public interface IReadService
    {
        public Task<T> Read<T>(string id);
    }
}
