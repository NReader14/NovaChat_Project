// Author: Connor Hay
namespace NovaChat.Controllers;

// A ViewModel for managing app-wide attributes
public class GlobalViewModel
{
    public bool DrawerIsOpen { get; set; }
    
    public event Action? OnStateChanged;

    public void TapDrawer()
    {
        DrawerIsOpen = !DrawerIsOpen;
        OnStateChanged?.Invoke();
    }
}