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
       void Converter() 
        {
            // Arrange
            ConvertDialogueToJSON converter = new ConvertDialogueToJSON();
            JObject converted;
            // Act
            converted = converter.Convert(new DialogModel());
            //Assert
            Assert.IsType<JObject>(converted);
        }


    }
}
