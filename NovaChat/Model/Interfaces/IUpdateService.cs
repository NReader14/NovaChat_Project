// Author Zoe Gough 
namespace NovaChat.Model.Interfaces
{
    public interface IUpdateService<T> // Generic interface for updating data of type T in a data store
    {
        public Task Update(T input); // Method to update data of type T in a data store
    }
}
