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
            return _timeCalculatorModel.CalculateTime();
        }

        public List<TimeZoneInfo> GetTimezones()
        {
            return TimeZoneInfo.GetSystemTimeZones().ToList();
        }
    }
}
