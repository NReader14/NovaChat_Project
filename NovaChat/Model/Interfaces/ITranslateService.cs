namespace NovaChat.Model.Interfaces
{
    public interface ITranslateService <T>
    {
        public Task<string> translate(string input, T language);
    }
}
