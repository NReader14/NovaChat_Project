// Author: Connor Hay
namespace NovaChat.Controllers.Interfaces;

public interface IConverter<T, U>
{
    public U Convert(T source);
}