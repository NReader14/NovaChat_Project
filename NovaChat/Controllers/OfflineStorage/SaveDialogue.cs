using Newtonsoft.Json.Linq;
using NovaChat.Model.Dialog;
using NovaChat.Model.Interfaces;
using NovaChat.Model.Repository;

namespace NovaChat.Controllers.OfflineStorage
{
    public class SaveDialogue
    {
      public void SaveDialog()
        { 
            IFileRepository fileRepository = new FileRepository();
            List<DialogModel> dialogs;
            DialogRepository dialogRepository;

            ConvertDialogueToJSON convertDialogToJson = new ConvertDialogueToJSON();
            fileRepository.Save(convertDialogToJson.Convert(dialogs));
        }
    }
}
