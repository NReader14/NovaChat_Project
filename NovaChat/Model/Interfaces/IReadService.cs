namespace NovaChat.Model.Interfaces
{
    public interface IReadService<T>
    {
        public Task<T> Read<T>(string id);
    }
}
