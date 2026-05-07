// Author: Connor Hay
using NovaChat.Model.Dialog;
using NovaChat.Model.Interfaces;

namespace NovaChat.Fakes;

public class FakeDialogRepository : IInsertService<DialogModel>, IReadService<string, DialogModel>
{
    private Dictionary<string, DialogModel> _dialogs = new Dictionary<string, DialogModel>();
    
    public async Task Insert(DialogModel input)
    {
        _dialogs.Add(DateTime.Now.ToLongDateString(), input);
    }


    public async Task<DialogModel> Read(string input)
    {
        return _dialogs[input];
    }
}