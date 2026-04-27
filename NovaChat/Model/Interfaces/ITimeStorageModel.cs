namespace NovaChat.Model.Interfaces
{
    public interface ITimeStorageModel
    {
        void storeOffset(TimeSpan offset);
        TimeSpan retrieveOffset();
    }
}
