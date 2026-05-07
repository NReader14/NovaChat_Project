using NovaChat.Model.FakeAIProccessing;
using System;
using System.Collections.Generic;
using System.Text;
using Xunit;

namespace NovaTest.FakeAIProccessing
{
    public class NounCheckerTest
    {
        [Fact]
        public void NounChecker_RetrunsNoun_WhenFound()
        {
            //Arrange
            var nounChecker = new NounCheckerModel();

            //Act
            string? result = nounChecker.DetectKeyWord("I like dogs");

            //Assert
            Assert.Equal("dogs", result);
        }

        [Fact]
        public void NounChecker_ReturnsEmpty_WhenNotFound()
        {
            //Arrange
            var nounChecker = new NounCheckerModel();

            //Act
            string? result = nounChecker.DetectKeyWord("test");

            //Assert
            Assert.Null(result);
        }
    }
}
