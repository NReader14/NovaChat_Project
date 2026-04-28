using NovaChat.Model.Interfaces;

namespace NovaChat.Model.Time
{
    public class TimeStorageModel : ITimeStorageModel
    {
        private TimeSpan timeOffset = TimeSpan.Zero;

        public TimeSpan retrieveOffset()
        {
            return timeOffset;
        }

        public void storeOffset(TimeSpan offset)
        {
           timeOffset = offset;
        }
    }
}
