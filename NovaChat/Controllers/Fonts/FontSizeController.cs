// Author Zoe Gough 
using NovaChat.Controllers.Checkers;
using NovaChat.Model;
using NovaChat.Views.Components.Elements;

namespace NovaChat.Controllers.Fonts
{
    public class FontSizeController // Class to control font size settings
    {
        private float _fontSize;
        
        private RangeChecker _rangeChecker;
        private FontSizeController(float fontsize, RangeChecker rangeChecker) // Private constructor to initialize font size and range checker
        {
            _fontSize = fontsize;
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
