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
            var inputFilter = new InputFilterModel();
            string? result = inputFilter.DetectKeyWord("this is a badword");
            Assert.Equal("Filtered", result);
        }

        [Fact]
        public void InputFilter_ReturnsEmpty_WhenNotFound()
        {
            var inputFilter = new InputFilterModel();
            string? result = inputFilter.DetectKeyWord("test");
            Assert.Null(result);
        }
    }
}
