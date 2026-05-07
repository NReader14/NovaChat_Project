// Author: Connor Hay
namespace NovaChat.Model.Interfaces;

public interface IReadAllService<T>
{
    public Task<List<T>> ReadAll();
}