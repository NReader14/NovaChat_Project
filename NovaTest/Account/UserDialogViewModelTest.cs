// Author: Connor Hay
using Moq;
using NovaChat.Controllers.Account;
using NovaChat.Model.Account;

namespace NovaTest.Account;

public class UserDialogViewModelTest
{
    [Fact]
    public void SubmitDetails()
    {
        // Arrange
        Mock<UserRepository> mockUserRepository = new Mock<UserRepository>();
        mockUserRepository.Setup(m => m.Update(It.IsAny<UserModel>()));
        UserDialogViewModel viewModel = new UserDialogViewModel(mockUserRepository.Object, It.IsAny<UserModel>());
        
        // Act
        viewModel.SubmitDetails();
        
        // Assert
        mockUserRepository.Verify(m => m.Update(It.IsAny<UserModel>()), Times.Once);
    }
}