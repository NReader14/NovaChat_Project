// Author Zoe Gough 
namespace NovaChat.Model.Interfaces
{
    public interface IReadService<T, U> // Generic interface for reading data of type U from a data store based on input of type T
    {
        public Task<U> Read(T input); // Method to read data of type U from a data store based on input of type T
    }
}
