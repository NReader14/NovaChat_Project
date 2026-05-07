namespace NovaChat.Model.Interfaces
{
    public interface IFakeAIMessageProcessorModel
    {
        public (int min, int max) proccessMessage(int messageGroup, bool includesNoun);
    }
}
