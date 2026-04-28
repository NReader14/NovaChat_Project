using NovaChat.Model.Enums;

namespace NovaChat.Fakes
{
    public class FakeConfigModel
    {
        FontEnum font;
        int fontSize;

        public FakeConfigModel(FontEnum font, int fontSize)
        {
            this.font = font;
            this.fontSize = fontSize;
        }
    }
}
