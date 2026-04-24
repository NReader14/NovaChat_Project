using NovaChat.Model.Enums;
using NovaChat.Views.Components.Elements.Interfaces;

namespace NovaChat.Controllers.Fonts
{
    public class FontRadioButtonControler
    {
        IRadioButton<FontEnum> _view;
        SaveStateEnum _state;
        FontRadioButtonControler(IRadioButton<FontEnum> radioButton, SaveStateEnum state)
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
