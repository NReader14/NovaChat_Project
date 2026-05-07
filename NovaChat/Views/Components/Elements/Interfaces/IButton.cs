// Author Zoe Gough 
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

namespace NovaChat.Views.Components.Elements.Interfaces
{
    public interface IButton
    {
        EventCallback <MouseEventArgs> OnClick { get; }
    }
}
