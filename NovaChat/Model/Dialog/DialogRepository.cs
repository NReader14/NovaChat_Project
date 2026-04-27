using NovaChat.Controllers.Interfaces;
using NovaChat.Model.Firestore;
using NovaChat.Model.Interfaces;

namespace NovaChat.Model.Dialog;

public class DialogRepository : IInsertService<DialogModel>//, IReadService<DialogModel,DialogModel>
{
    private IConverter<DialogModel, Dictionary<string, object>> _converter;

    private IInsertService<DialogModel> _service;
   // private IReadService<DialogModel, DialogModel> _readService;
   // public DialogRepository(IReadService<DialogModel, DialogModel> readService)
    //{
    //    _readService = readService;
   // }

    public DialogRepository(IConverter<DialogModel, Dictionary<string, object>> converter, IInsertService<DialogModel> service)
    {
        _converter = converter;
        _service = service;
    }

    public async Task Insert(DialogModel input)
    {
        throw new NotImplementedException();
    }

 //   public async Task<DialogModel> Read(DialogModel input)
   // {
        // Implement the logic to read a DialogModel from the database using the _readService
      //  throw new NotImplementedException();
    //}

}