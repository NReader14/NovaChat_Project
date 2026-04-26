using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json.Linq;
using NovaChat.Model.Repository;

namespace NovaTest.SaveOffline
{
    public class SaveFileTest
    {
        [Fact]
        public void SaveFile_Success()
        {
            // Arrange
            FileRepository fileRepository = new FileRepository();
            JObject jsonDialogue = new JObject();
            jsonDialogue.Add("test", "value");
            jsonDialogue.Add("test2", "value2");
            // Act
            fileRepository.Save(jsonDialogue);
            // Assert
            
        }
    }
}
