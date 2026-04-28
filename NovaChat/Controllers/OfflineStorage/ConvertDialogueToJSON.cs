// Author Zoe Gough 
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using NovaChat.Controllers.Interfaces;
using NovaChat.Model.Dialog;

namespace NovaChat.Controllers.OfflineStorage
{
    public class   ConvertDialogueToJSON : IConverter <List<DialogModel>, JObject>
    {
        public JObject Convert(List<DialogModel> dialogs)
        {
            String Jsonfile;
            Jsonfile = JsonConvert.SerializeObject(dialogs,Formatting.Indented);
            JArray JsonJArray = JArray.Parse(Jsonfile);
            JObject ReturnValue = new JObject();
            ReturnValue["dialogs"] = JsonJArray;
            return ReturnValue;

        }
    }
}
