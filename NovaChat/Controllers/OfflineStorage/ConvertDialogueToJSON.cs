using Newtonsoft.Json.Linq;
using NovaChat.Controllers.Interfaces;
using NovaChat.Model.Dialog;

namespace NovaChat.Controllers.OfflineStorage
{
    public class   ConvertDialogueToJSON : IConverter <DialogModel, JObject>
    {
        public JObject Convert(DialogModel Dialog)
        {
            JObject jsonObject = new JObject
            {
                
            };
            return jsonObject;
        }
    }
}
