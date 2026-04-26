using Newtonsoft.Json.Linq;
using NovaChat.Model.Dialog;
using NovaChat.Model.Enums;
using NovaChat.Views.Components.Elements.Interfaces;

namespace NovaChat.Controllers.OfflineStorage
{
    public class SaveButtonController
    {
        private IButton _view;
        private SaveStateEnum _state;
        private DialogModel _dialog;


        public SaveButtonController(IButton view, SaveStateEnum state, DialogModel dialog)
        {
            _view = view;
            _state = state;
            _dialog = dialog;
        }
        private void Save()
        {
            // TODO Implement
            throw new NotImplementedException();

        }
    }
}
