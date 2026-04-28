using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json.Linq;
using NovaChat.Controllers.OfflineStorage;
using NovaChat.Model.Dialog;

namespace NovaTest.SaveOffline
{
    public class ConvertDialogToJson
    {
        [Fact]
       public void Converter() 
        {
            // Arrange
            ConvertDialogueToJSON converter = new ConvertDialogueToJSON();
            JObject converted;
            List<DialogModel> dialogs = new List<DialogModel>();
            dialogs.Add(new DialogModel("Prompt1", "Response1"));
            dialogs.Add(new DialogModel("Prompt2", "Response2"));
            // Act
            converted = converter.Convert(dialogs);
            //Assert
            Assert.IsType<JObject>(converted);
        }


    }
}
