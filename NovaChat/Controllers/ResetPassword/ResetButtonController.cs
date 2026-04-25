using NovaChat.Views.Components.Elements.Interfaces;

namespace NovaChat.Controllers.ResetPassword
{
    public class ResetButtonController
    {
        private IButton _view;
        public ResetButtonController(IButton view)
        {
            _view = view;
        }
        private void ResetPassword()
        {
            // TODO Implement
            throw new NotImplementedException();
        }
    }
}
