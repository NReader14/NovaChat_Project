using Newtonsoft.Json.Linq;
using NovaChat.Controllers.Shared;
using NovaChat.Model.Dialog;

namespace NovaChat.Controllers.OfflineStorage
{
    public class   ConvertDialogueToJSON : IConverter <DialogModel, JObject>
    {
        public JObject Convert(DialogModel Dialog)
        {
            // TODO Implement
            throw new NotImplementedException();
        }
    }
}
