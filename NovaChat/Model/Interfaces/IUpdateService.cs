namespace NovaChat.Model.Interfaces
{
    public interface IUpdateService <T>
    {
        public Task update(T input);
    }
}
