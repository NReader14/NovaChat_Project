namespace NovaChat.Model.Interfaces
{
    public interface IFakeAIRetrieverModel
    {
        string retrieveMessage(int min, int max);
    }
}
