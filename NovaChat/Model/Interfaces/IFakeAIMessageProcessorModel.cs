namespace NovaChat.Model.Interfaces
{
    public interface IFakeAIMessageProcessorModel
    {
        public (int max, int min) proccessMessage(int messageGroup, bool includesNoun);
    }
}
