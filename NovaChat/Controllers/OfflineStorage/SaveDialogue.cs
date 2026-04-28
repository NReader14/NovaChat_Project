using Newtonsoft.Json.Linq;
using NovaChat.Model.Dialog;
using NovaChat.Model.Repository;

namespace NovaChat.Controllers.OfflineStorage
{
    public class SaveDialogue
    {
      public void SaveDialog(DialogModel dialogModel, FileRepository fileRepository)
        {
            ConvertDialogueToJSON convertDialogToJson = new ConvertDialogueToJSON();
            fileRepository.Save(convertDialogToJson.Convert(dialogModel));
        }
    }
}
