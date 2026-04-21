namespace NovaChat.Model.Interfaces
{
    public interface IInsertService <T>
    {
        public Task insert(T input);
    }
}
