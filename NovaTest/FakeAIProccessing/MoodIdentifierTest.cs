using NovaChat.Model.FakeAIProccessing;
using System;
using System.Collections.Generic;
using System.Text;
using Xunit;

namespace NovaTest.FakeAIProccessing
{
    public class MoodIdentifierTest
    {
        [Fact]
        public void MoodChecker_RetrunsMood_WhenFound()
        {
            var moodChecker = new MoodIdentifierModel();
            string? result = moodChecker.DetectKeyWord("I am happy");
            Assert.Equal("happy", result);
        }

        [Fact]
        public void Mood_ReturnsEmpty_WhenNotFound()
        {
            var moodChecker = new MoodIdentifierModel();
            string? result = moodChecker.DetectKeyWord("test");
            Assert.Null(result);
        }
    }
}
