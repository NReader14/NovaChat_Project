using NovaChat.Model.Dialog;
using NovaChat.Model.Enums;
using NovaChat.Model.Repository;

namespace NovaChat.Controllers.OfflineStorage
{
    public class SaveButtonController
    {
        private SaveStateEnum _state;

        public SaveButtonController()
        {
            _state = SaveStateEnum.SaveIcon;
        }

        public SaveButtonController(SaveStateEnum state)
        {
            _state = state;
        }
        
        public void Save()
        {
            // TODO Implement
            SaveDialogue saveDialogue = new SaveDialogue();
            FileRepository fileRepository = new FileRepository();
            saveDialogue.SaveDialog(new DialogModel(), fileRepository);
        }
    }
}
