using Newtonsoft.Json.Linq;
using NovaChat.Model.Dialog;
using NovaChat.Model.Enums;
using NovaChat.Views.Components.Elements.Interfaces;

namespace NovaChat.Controllers.OfflineStorage
{
    public class SaveButtonControler
    {
        private IButton _view;
        private SaveStateEnum _state;

        SaveButtonControler(IButton view, SaveStateEnum state, DialogModel dialog)
        {
            _view = view;
            _state = state;
        }
        private void Save()
        {
            // TODO Implement
            throw new NotImplementedException();

        }
    }
}
