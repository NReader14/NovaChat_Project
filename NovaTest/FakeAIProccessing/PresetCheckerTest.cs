using NovaChat.Model.FakeAIProccessing;
using System;
using System.Collections.Generic;
using System.Text;
using Xunit;

namespace NovaTest.FakeAIProccessing
{
    public class PresetCheckerTest
    {
        [Fact]
        public void PresetCheck_RetrunsKeyWord_WhenFound()
        {
            //Arrange
            var presetChecker = new PresetCheckerModel();

            //Act
            string? result = presetChecker.DetectKeyWord("i wanna presettest");

            //Assert
            Assert.Equal("test", result);
        }

        [Fact]
        public void PresetCheck_ReturnsEmpty_WhenNotFound()
        {
            //Arrange
            var presetChecker = new PresetCheckerModel();

            //Act
            string? result = presetChecker.DetectKeyWord("test");

            //Assert
            Assert.Null(result);
        }
    }
}
