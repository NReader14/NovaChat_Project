using Microsoft.AspNetCore.Mvc;
using Moq;
using NovaChat.Controllers.Time;
using NovaChat.Model.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;
using Xunit;

namespace NovaTest.TimeCalculation
{
    public class TimeControllerTest
    {
        [Fact]
        public void TimeController_RetrieveTime_ReturnedDateTime()
        {
            //Arrange
            var mockCalculator = new Mock<ITimeCalculatorModel>();
            mockCalculator.Setup(x => x.CalculateTime()).Returns(DateTime.Now);

            var timeController = new TimeController(mockCalculator.Object);
            
            //Act
            DateTime result = timeController.retreiveTime();

            //Assert
            Assert.IsType<DateTime>(result);
        }

        [Fact]
        public void TimeController_ChangeOffset_DoesNotThrowException()
        {
            //Arrange
            var mockCalculator = new Mock<ITimeCalculatorModel>();
            var timeController = new TimeController(mockCalculator.Object);

            //Act
            var exception = Record.Exception(() => timeController.changeOffset("GMT Standard Time"));

            //Assert
            Assert.Null(exception);
        }
    }
}
