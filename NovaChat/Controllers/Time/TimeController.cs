using NovaChat.Controllers.Interfaces;
using NovaChat.Model.Interfaces;

namespace NovaChat.Controllers.Time
{
    public class TimeController : ITimeController
    {
        private readonly ITimeCalculatorModel _timeCalculatorModel;
        public TimeController(ITimeCalculatorModel timeCalculatorModel) 
        {
            _timeCalculatorModel = timeCalculatorModel;
        }
        public void changeOffset(string OffsetType)
        {
           _timeCalculatorModel.SetOffset(OffsetType);
        }

        public DateTime retreiveTime()
        {
            // Retruns time calculated by offset
            return _timeCalculatorModel.CalculateTime();
        }

        public List<TimeZoneInfo> GetTimezones()
        {
            // Gets all timezones saved on the local system
            return TimeZoneInfo.GetSystemTimeZones().ToList();
        }
    }
}
