using NovaChat.Model.Enums;
using NovaChat.Views.Components.Elements.Interfaces;

namespace NovaChat.Controllers.Fonts
{
    public class FontRadioButtonController
    {
        private IRadioButton<FontEnum> _view;
       private SaveStateEnum _state;
       private FontRadioButtonController(IRadioButton<FontEnum> radioButton, SaveStateEnum state)
        {
            _view = radioButton;
            _state = state;
        }
        private SaveStateEnum SaveButton(SaveStateEnum state)
        {
            // TODO Implement
            throw new NotImplementedException();
        }
    }
}
