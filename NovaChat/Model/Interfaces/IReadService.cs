namespace NovaChat.Model.Interfaces
{
    public interface IReadService
    {
        public Task<T> read<T>(string id);
    }
}
