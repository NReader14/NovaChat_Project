namespace NovaChat.Controllers;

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