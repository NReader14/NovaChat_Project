// Author Zoe Gough 
namespace NovaChat.Controllers.Interfaces
{
  
    public interface IChecker<T> // an interface for checking if a value meets a certain condition, used for password complexity checks
    {
        public bool Check(T val); // checks if the value meets the condition, returns true if it does, false otherwise
    }
}
