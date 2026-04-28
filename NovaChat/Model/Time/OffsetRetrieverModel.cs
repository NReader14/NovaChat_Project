using Google.Api;
using Google.Type;
using NovaChat.Model.Interfaces;

namespace NovaChat.Model.Time
{
    public class OffsetRetrieverModel : IOffsetRetrieverModel
    {
        public TimeSpan RetrieveOffset(string id)
        {
            // Returns offset according to UTC time
            return TimeZoneInfo.FindSystemTimeZoneById(id).GetUtcOffset(System.DateTime.UtcNow);
        }
    }
}
