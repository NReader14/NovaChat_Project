using Moq;
using NovaChat.Controllers.OfflineStorage;
using NovaChat.Model.Dialog;
using NovaChat.Model.Repository;
using System;
using System.Collections.Generic;
using System.Text;

namespace NovaTest.SaveOffline
{
    public class SaveDialogTest
    {
        [Fact]
        public void SaveDialog_Success()
        {
            //Arrange 
            SaveDialogue saveDialog;
            DialogModel dialogModel;
            dialogModel = new DialogModel();
            Mock<FileRepository> mockSaveDialog = new Mock<FileRepository>();
            mockSaveDialog.Setup(x => x.Save(It.IsAny<Newtonsoft.Json.Linq.JObject>())).Verifiable();

            saveDialog = new SaveDialogue();
            saveDialog.SaveDialog(dialogModel, mockSaveDialog.Object);
            //Assert

        }
    }
}
