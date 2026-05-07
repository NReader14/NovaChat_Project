// Author Zoe Gough 
using NovaChat.Model.Dialog;
using NovaChat.Model.Enums;
using NovaChat.Model.Interfaces;
using NovaChat.Model.Repository;

namespace NovaChat.Controllers.OfflineStorage // Controller class for handling save button functionality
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
            
            SaveDialogue saveDialogue = new SaveDialogue();
            saveDialogue.SaveDialog();
        }
    }
}
