// Author Zoe Gough 
using Newtonsoft.Json.Linq;
using NovaChat.Fakes;
using NovaChat.Model.Dialog;
using NovaChat.Model.Interfaces;
using NovaChat.Model.Repository;

namespace NovaChat.Controllers.OfflineStorage
{
    public class SaveDialogue
    {
      public void SaveDialog() // Saves the dialogue data to a JSON file using the FileRepository and ConvertDialogueToJSON classes
        {
            IReadService<string,List<DialogModel>> readService;
            IFileRepository fileRepository = new FileRepository();
            List<DialogModel> dialogs;
           FakeDialogReposRead fakeDialogReposReader = new FakeDialogReposRead();
            dialogs = fakeDialogReposReader.Read("hello").Result;

            ConvertDialogueToJSON convertDialogToJson = new ConvertDialogueToJSON();
            fileRepository.Save(convertDialogToJson.Convert(dialogs));
        }
    }
}
