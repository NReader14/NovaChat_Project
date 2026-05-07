// Author Zoe Gough 
namespace NovaChat.Model.Interfaces
{
    public interface IReadService<T, U>
    {
        public Task<U> Read(T input);
    }
}
