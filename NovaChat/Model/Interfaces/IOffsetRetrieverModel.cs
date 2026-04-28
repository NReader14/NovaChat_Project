namespace NovaChat.Model.Interfaces
{
    public interface IOffsetRetrieverModel
    {
        TimeSpan RetrieveOffset(string offsetType);
    }
}
