using Moq;
using NovaChat.Controllers.Account;
using NovaChat.Model.Account;

namespace NovaTest.Account;

public class UserDialogViewModelTest
{
    // [Fact]
    // public void ChangeName()
    // {
    //     // Arrange
    //     Mock<UserRepository> mockUserRepository = new Mock<UserRepository>();
    //     mockUserRepository.Setup(m => m.Update(It.IsAny<UserModel>()));
    //     UserController controller = new UserController(mockUserRepository.Object);
    //     
    //     // Act
    //     controller.ChangeName("Brian");
    //     
    //     // Assert
    //     mockUserRepository.Verify(m => m.Update(It.IsAny<UserModel>()), Times.Once);
    //     
    // }
    //
    // [Fact]
    // public void ChangeDob()
    // {
    //     // Arrange
    //     Mock<UserRepository> mockUserRepository = new Mock<UserRepository>();
    //     mockUserRepository.Setup(m => m.Update(It.IsAny<UserModel>()));
    //     UserController controller = new UserController(mockUserRepository.Object);
    //     
    //     // Act
    //     controller.ChangeDob(It.IsAny<DateTime>());
    //     
    //     // Assert
    //     mockUserRepository.Verify(m => m.Update(It.IsAny<UserModel>()), Times.Once);
    // }
    //
    // [Fact]
    // public void ChangeAddress()
    // {
    //     // Arrange
    //     Mock<UserRepository> mockUserRepository = new Mock<UserRepository>();
    //     mockUserRepository.Setup(m => m.Update(It.IsAny<UserModel>()));
    //     UserController controller = new UserController(mockUserRepository.Object);
    //     
    //     // Act
    //     controller.ChangeAddress(It.IsAny<string>());
    //     
    //     // Assert
    //     mockUserRepository.Verify(m => m.Update(It.IsAny<UserModel>()), Times.Once);
    // }
    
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