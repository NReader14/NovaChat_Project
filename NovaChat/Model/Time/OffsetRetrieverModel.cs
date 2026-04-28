using Google.Api;
using Google.Type;
using NovaChat.Model.Interfaces;

namespace NovaChat.Model.Time
{
    public class OffsetRetrieverModel : IOffsetRetrieverModel
    {
        public TimeSpan RetrieveOffset(string id)
        {
            return TimeZoneInfo.FindSystemTimeZoneById(id).GetUtcOffset(System.DateTime.UtcNow);
        }
    }
}
