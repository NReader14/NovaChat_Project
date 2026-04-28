// Author Zoe Gough 
namespace NovaChat.Model.Interfaces
{
    public interface IInsertService<T>
    {
        public Task Insert(T input);
    }
}
