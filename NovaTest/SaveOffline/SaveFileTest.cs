using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json.Linq;
using NovaChat.Model.Dialog;
using NovaChat.Model.Repository;
using NovaChat.Controllers.OfflineStorage;
using Moq;
using NovaChat.Model.Interfaces;

namespace NovaTest.SaveOffline

{
    public class SaveFileTest
    {
        [Fact]
        public void SaveFile_Success_Mock()
        {
            // Arrange
            Mock<IFileRepository> mockFileRepository = new Mock<IFileRepository>();

            ConvertDialogueToJSON convertDialogToJson = new ConvertDialogueToJSON();
            List<DialogModel> Dialog = new List<DialogModel>();
            Dialog.Add(new DialogModel("Hello", "Hi there!"));
            Dialog.Add(new DialogModel("How are you?", "I'm doing well, thank you!"));
            // Act
            mockFileRepository.Setup(repo => repo.Save(It.IsAny<JObject>())).Verifiable();
            JObject jsonDialogue = convertDialogToJson.Convert(Dialog);
            mockFileRepository.Object.Save(jsonDialogue);
            // Assert
            mockFileRepository.Verify(repo => repo.Save(It.IsAny<JObject>()), Times.Once);

        }

    }
}
