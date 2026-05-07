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
            var presetChecker = new PresetCheckerModel();
            string? result = presetChecker.DetectKeyWord("i wanna presettest");
            Assert.Equal("test", result);
        }

        [Fact]
        public void PresetCheck_ReturnsEmpty_WhenNotFound()
        {
            var presetChecker = new PresetCheckerModel();
            string? result = presetChecker.DetectKeyWord("test");
            Assert.Null(result);
        }
    }
}
