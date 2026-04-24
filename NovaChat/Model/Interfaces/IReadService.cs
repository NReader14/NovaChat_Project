namespace NovaChat.Model.Interfaces
{
    public interface IReadService<T, U>
    {
        public Task<T> Read(U data);
    }
}
