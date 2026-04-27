using Moq;
using Newtonsoft.Json.Linq;
using NovaChat.Controllers.OfflineStorage;
using NovaChat.Model.Dialog;
using NovaChat.Model.Interfaces;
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
            List<DialogModel> dialogModel;
            dialogModel = new List<DialogModel>();
           FileRepository fileRepository = new FileRepository();
            saveDialog = new SaveDialogue();
            //Act
            saveDialog.SaveDialog(dialogModel, fileRepository);
            //Assert

        }
    }
}
