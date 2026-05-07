using NovaChat.Model.FakeAIProccessing;
using System;
using System.Collections.Generic;
using System.Text;
using Xunit;

namespace NovaTest.FakeAIProccessing
{
    public class InputFilterTest
    {
        [Fact]
        public void InputFilter_ReturnsFiltered_WhenFound()
        {
            //Arrange
            var inputFilter = new InputFilterModel();

            //Act
            string? result = inputFilter.DetectKeyWord("this is a badword");

            //Assert
            Assert.Equal("Filtered", result);
        }

        [Fact]
        public void InputFilter_ReturnsEmpty_WhenNotFound()
        {
            //Arrange
            var inputFilter = new InputFilterModel();

            //Act
            string? result = inputFilter.DetectKeyWord("test");

            //Assert
            Assert.Null(result);
        }
    }
}
