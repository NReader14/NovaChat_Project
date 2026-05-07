// Author Zoe Gough
using NovaChat.Model.Dialog;
using NovaChat.Model.Interfaces;

namespace NovaChat.Fakes
{
    public class FakeDialogReposRead : IReadService<string,List<DialogModel>> // Fake implementation of the IReadService interface that returns a list of DialogModel objects based on the input string
    {
        public Task<List<DialogModel>> Read(string input) // Fake implementation of the Read method that returns a list of DialogModel objects based on the input string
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
