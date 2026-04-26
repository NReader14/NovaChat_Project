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
            Mock mockSaveDialog = new Mock<FileRepository>();
            //Act
            saveDialog = new SaveDialogue();
            saveDialog.SaveDialog(dialogModel);
            //Assert

        }
    }
}
