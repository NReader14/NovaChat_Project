namespace NovaChat.Controllers.Shared;

public interface IConverter<T, U>
{
    public U Convert(T source);
}