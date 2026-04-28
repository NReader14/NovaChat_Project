using Google.Api;
using NovaChat.Model.Interfaces;

namespace NovaChat.Model.Time
{
    public class TimeCalculatorModel : ITimeCalculatorModel
    {
        private readonly IOffsetRetrieverModel _offsetRetrieverModel;
        private readonly ITimeStorageModel _timeStorageModel;
        public TimeCalculatorModel(IOffsetRetrieverModel offsetRetrieverModel, ITimeStorageModel timeStorageModel)
        {
            _offsetRetrieverModel = offsetRetrieverModel;
            _timeStorageModel = timeStorageModel;
            
        }
        public DateTime CalculateTime()
        {
            TimeSpan offset = _timeStorageModel.retrieveOffset();
            return DateTime.UtcNow + offset;
        }

        public void SetOffset(string offsetType)
        {
            TimeSpan offset = _offsetRetrieverModel.RetrieveOffset(offsetType);
            _timeStorageModel.storeOffset(offset);
        }
    }
}
