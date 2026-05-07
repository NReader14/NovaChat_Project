// Author: Connor Hay
namespace NovaChat.Model.Dialog;

// Model class for Dialog data
public class DialogModel
{
    private string _prompt;

    private string _response;

    public string Prompt {get => _prompt;}
    public string Response {get => _response;}
    
    public DialogModel(string prompt, string response)
    {
        _prompt = prompt;
        _response = response;
    }
}