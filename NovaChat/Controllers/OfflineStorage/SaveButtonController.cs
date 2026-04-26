using NovaChat.Model.Enums;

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
            throw new NotImplementedException();

        }
    }
}
