using NovaChat.Controllers.Checkers;
using NovaChat.Model;
using NovaChat.Views.Components.Elements;

namespace NovaChat.Controllers.Fonts
{
    public class FontSizeControler
    {
        float fontSize;
        private FontSizeView _view;
         private RangeChecker _rangeChecker = new RangeChecker();
        public FontSizeControler(float fontsize, FontSizeView view)
        {
            fontSize = fontsize;
            _view = view;
        }

        public void SetFontSize(float size)
        {
            throw new NotImplementedException();
        }
        public float GetFontSize()
        {

            throw new NotImplementedException();
        }

    }
}
