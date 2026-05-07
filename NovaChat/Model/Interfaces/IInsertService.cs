// Author Zoe Gough 
namespace NovaChat.Model.Interfaces
{
    public interface IInsertService<T> // Generic interface for inserting data of type T into a data store
    {
        public Task Insert(T input); // Method to insert data of type T into a data store
    }
}
