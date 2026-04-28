namespace NovaChat.Controllers.Interfaces
{
    public interface ITimeController
    {
        public DateTime retreiveTime();
        public void changeOffset(string OffsetType);
        public List<TimeZoneInfo> GetTimezones();
    }
}
