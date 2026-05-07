using NovaChat.Model.Interfaces;

namespace NovaChat.Model.Time
{
    public class TimeStorageModel : ITimeStorageModel
    {
        private TimeSpan timeOffset = TimeSpan.Zero;

        public TimeSpan retrieveOffset()
        {
            // Returns offset stored in variable
            return timeOffset;
        }

        public void storeOffset(TimeSpan offset)
        {
            // Saves time in variable
            Console.WriteLine(offset);
           timeOffset = offset;
        }
    }
}
