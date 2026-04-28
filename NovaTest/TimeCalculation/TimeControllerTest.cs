using Microsoft.AspNetCore.Mvc;
using NovaChat.Controllers.Time;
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
            var timeController = new TimeController();
            DateTime result = timeController.retreiveTime();
            Assert.IsType<DateTime>(result);
        }

        [Fact]
        public void TimeController_ChangeOffset_DoesNotThrowException()
        {
            var timeController = new TimeController();
            var exception = Record.Exception(() => timeController.changeOffset("GMT Standard Time"));
            Assert.Null(exception);
        }
    }
}
