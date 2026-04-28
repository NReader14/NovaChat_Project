using Moq;
using NovaChat.Model.Interfaces;
using NovaChat.Model.Time;
using System;
using System.Collections.Generic;
using System.Text;
using Xunit;

namespace NovaTest.TimeCalculations
{
    public class TimeCalculationTest
    {
        [Fact]
        public void SaveOffset_SavesOffset_AndCalculateTime()
        {
            var mockOffsetRetriever = new Mock<IOffsetRetrieverModel>();
            var mockTimeStorage = new Mock<ITimeStorageModel>();

            mockOffsetRetriever
                .Setup(x => x.RetrieveOffset("GMT Standard Time"))
                .Returns(TimeSpan.FromHours(0));

            var timeCalculator = new TimeCalculatorModel(mockOffsetRetriever.Object, mockTimeStorage.Object);
            timeCalculator.SetOffset("GMT Standard Time");
            DateTime result = timeCalculator.CalculateTime();
            Assert.IsType<DateTime>(result);
        }

        [Fact]
        public void CalculateTime_ThrowException_IncorrectID()
        {
            var mockOffsetRetriever = new Mock<IOffsetRetrieverModel>();
            var mockTimeStorage = new Mock<ITimeStorageModel>();

            var timeCalculator = new TimeCalculatorModel(mockOffsetRetriever.Object, mockTimeStorage.Object);
            Assert.Throws<TimeZoneNotFoundException>(() => timeCalculator.CalculateTime());
        }

    }
}
