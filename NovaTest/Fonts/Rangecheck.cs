using NovaChat.Controllers.Checkers;
using NovaChat.Controllers.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace NovaTest.Fonts
{
    public class Rangecheck
    {
        [Fact]
        public void TestRangeTrue()
        {
            //Arrange
            IChecker<int> checker = new RangeChecker();
            //Act
            bool result = checker.Check(70); // Should return true
            //Assert
            Assert.True(result);
        }
        [Fact]
        public void TestRangeFalse()
        {
            //Arrange
            IChecker<int> checker = new RangeChecker();
            //Act
            bool result = checker.Check(200); // Should return false
            //Assert
            Assert.False(result);
        }
        [Fact] 
        public void TestRangeNegative()
        {
            //Arrange
            IChecker<int> checker = new RangeChecker();
            //Act
            bool result = checker.Check(-10); // Should return false
            //Assert
            Assert.False(result);
        }
    }
}
