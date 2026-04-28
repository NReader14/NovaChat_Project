namespace NovaChat.Views.Components;

public interface IChatWindowView
{
    //Properties for the user interactions 
    string MessageInput { get; set; }

    //Actions which tells the view what it should do 
    void DisplayMessage(string message);
    void ShowError(string errorMessage);

    //Event is triggered when the user clicks the send button 
    event EventHandler SendButtonClicked;
}
