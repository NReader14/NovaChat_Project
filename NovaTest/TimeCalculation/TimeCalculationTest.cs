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
            //Arrange
            var mockOffsetRetriever = new Mock<IOffsetRetrieverModel>();
            var mockTimeStorage = new Mock<ITimeStorageModel>();
            mockOffsetRetriever
                .Setup(x => x.RetrieveOffset("GMT Standard Time"))
                .Returns(TimeSpan.FromHours(0));
            var timeCalculator = new TimeCalculatorModel(mockOffsetRetriever.Object, mockTimeStorage.Object);

            //Act
            timeCalculator.SetOffset("GMT Standard Time");

            //Assert
            DateTime result = timeCalculator.CalculateTime();
            Assert.IsType<DateTime>(result);
        }

        [Fact]
        public void RetrieveOffset_ThrowException_IncorrectID()
        {
            //Arrange
            var offsetRetrieverModel = new OffsetRetrieverModel();

            //Assert
            Assert.Throws<TimeZoneNotFoundException>(() => offsetRetrieverModel.RetrieveOffset("Normal Time"));
        }

    }
}
