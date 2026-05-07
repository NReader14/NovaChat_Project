// Author Zoe Gough 
namespace NovaChat.Model.Interfaces
{
    public interface IUpdateService<T>
    {
        public Task Update(T input);
    }
}
