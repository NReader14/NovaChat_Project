using NovaChat.Model.Dialog;
using NovaChat.Model.Interfaces;

namespace NovaChat.Fakes
{
    public class FakeDialogReposRead : IReadService<string,List<DialogModel>>
    {
        public Task<List<DialogModel>> Read(string input)
        {
           List <DialogModel> fakeData = new List<DialogModel>
            {
                new DialogModel("Hello", "Hi there!"),
                new DialogModel("How are you?", "I'm good, thanks!"),
                new DialogModel("What's your name?", "I'm NovaChat."),
            };
            return Task.FromResult(fakeData);
        }
    }
}
