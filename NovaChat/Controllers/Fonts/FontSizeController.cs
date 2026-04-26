using NovaChat.Controllers.Checkers;
using NovaChat.Model;
using NovaChat.Views.Components.Elements;

namespace NovaChat.Controllers.Fonts
{
    public class FontSizeController
    {
        private float _fontSize;
        private FontSizeView _view;
        private RangeChecker _rangeChecker;
        private FontSizeController(float fontsize, FontSizeView view, RangeChecker rangeChecker)
        {
            _fontSize = fontsize;
            _view = view;
            _rangeChecker = rangeChecker;
        }

        private void SetFontSize(float size)
        {
            throw new NotImplementedException();
        }
        private float GetFontSize()
        {

            throw new NotImplementedException();
        }

    }
}
