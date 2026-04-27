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
            var nounChecker = new NounCheckerModel();
            string? result = nounChecker.DetectKeyWord("I like dogs");
            Assert.Equal("dogs", result);
        }

        [Fact]
        public void NounChecker_ReturnsEmpty_WhenNotFound()
        {
            var nounChecker = new NounCheckerModel();
            string? result = nounChecker.DetectKeyWord("test");
            Assert.Null(result);
        }
    }
}
