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
            var timeCalculator = new TimeCalculatorModel();
            timeCalculator.SetOffset("GMT Standard Time");
            DateTime result = timeCalculator.CalculateTime();
            Assert.IsType<DateTime>(result);
        }

        [Fact]
        public void CalculateTime_ThrowException_IncorrectID()
        {
            var timeCalculator = new TimeCalculatorModel();
            Assert.Throws<TimeZoneNotFoundException>(() => timeCalculator.CalculateTime());
        }
        
    }
}
