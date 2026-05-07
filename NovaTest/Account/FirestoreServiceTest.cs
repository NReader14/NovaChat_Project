// Author: Connor Hay

using Google.Cloud.Firestore;
using Moq;
using NovaChat.Model.Firestore;
using NovaChat.Model.Interfaces;

namespace NovaTest.Account;

public class FirestoreServiceTest
{
    [Fact]
    public async Task Update()
    {
        // Arrange
        Mock<FirestoreDb> mock = new Mock<FirestoreDb>();
        IUpdateService<Dictionary<string, object>> firestore = new FirestoreService(mock.Object);

        // Act
        await firestore.Update(It.IsAny<Dictionary<string, object>>());

        // Assert
        mock.Verify(m =>
            m.Collection(It.IsAny<string>()).Document(It.IsAny<string>())
                .SetAsync(It.IsAny<Dictionary<string, object>>()), Times.Once);
    }

    [Fact]
    public async Task Insert()
    {
        // Arrange
        Mock<FirestoreDb> mock = new Mock<FirestoreDb>();
        IInsertService<Dictionary<string, object>> firestore = new FirestoreService(mock.Object);

        // Act
        await firestore.Insert(It.IsAny<Dictionary<string, object>>());

        // Assert
        mock.Verify(m =>
            m.Collection(It.IsAny<string>())
                .AddAsync(It.IsAny<Dictionary<string, object>>()), Times.Once);
    }
}