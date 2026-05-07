// Author: Connor Hay

using Moq;
using NovaChat.Controllers.Interfaces;
using NovaChat.Model.Account;
using NovaChat.Model.Interfaces;

namespace NovaTest.Account;

public class UserRepositoryTest
{
   [Fact]
   public async Task Update()
   {
      // Arrange
      Mock<IConverter<UserModel, Dictionary<string, object>>> converter = new Mock<IConverter<UserModel, Dictionary<string, object>>>();
      IUpdateService<UserModel> updater = new UserRepository(converter.Object);

      // Act
      await updater.Update(It.IsAny<UserModel>());

      // Assert
      converter.Verify(x => x.Convert(It.IsAny<UserModel>()), Times.Once);
   }

   [Fact]
   public async Task Read()
   {
      // Arrange
      Mock<IConverter<UserModel, Dictionary<string, object>>> converter = new Mock<IConverter<UserModel, Dictionary<string, object>>>();
      IReadService<string, UserModel> reader = new UserRepository(converter.Object);
      
      // Act
      UserModel result = await reader.Read(It.IsAny<string>());
      
      // Assert
      converter.Verify(x => x.Convert(It.IsAny<UserModel>()), Times.Once);
      Assert.NotNull(result);
   }
}