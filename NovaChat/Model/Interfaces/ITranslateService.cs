namespace NovaChat.Model.Interfaces
{
    public interface ITranslateService<T>
    {
        public Task<string> Translate(string input, T language);
    }
}
