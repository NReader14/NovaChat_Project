// Author Zoe Gough,  OpenAI (2026) ChatGPT response to query about Blazor global font setting using MVVM. 28 April. Available at: https://chat.openai.com/ (Accessed: 28 April 2026).
using Microsoft.JSInterop;
using NovaChat.Controllers.Fonts;
using NovaChat.Model.Enums;

namespace NovaChat.Model.Fonts
{
    public class TranslateFont
    {
        private readonly IJSRuntime jSRuntime;

        // JS runtime is injected so we can call browser APIs
        public TranslateFont(IJSRuntime js)
        {
            jSRuntime = js;
        }

        // Applies the current model values to CSS variables
        public async Task ApplyAsync(FontEnum fontEnum, int fontSize)
        {
            // Convert enum → actual CSS font-family string
            var font = fontEnum switch
            {
                FontEnum.Roboto => "'Roboto', sans-serif",
                FontEnum.Helvetica => "'Helvetica', sans-serif",
                FontEnum.TimesNewRoman => "'Times New Roman', serif",
                FontEnum.ComicSans => "'Comic Sans MS', cursive, sans-serif",
                FontEnum.Orbitron => "'Orbitron', sans-serif",
                FontEnum.BitcountGridDoubble=> "'Bitcount Grid Doubble', sans-serif",

                // Default fallback
                _ => "Helvetica, sans-serif"
            };

            // Set CSS variable --app-font on <html>
            await jSRuntime.InvokeVoidAsync(
                "document.documentElement.style.setProperty",
                "--app-font",
                font);

            // Set CSS variable --app-font-size on <html>
            await jSRuntime.InvokeVoidAsync(
                "document.documentElement.style.setProperty",
                "--app-font-size",
                $"{fontSize}px");
        }
    }
}

