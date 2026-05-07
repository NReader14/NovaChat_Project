using NovaChat.Model.FakeAIProccessing;
using NovaChat.Model.Interfaces;

namespace NovaChat.Model.FakeAIProccessing
{
    /// <summary>
    /// Class: FakeAIProccessingModel, entry point to get a Fake AI message output
    /// </summary>
    public class FakeAIProccessingModel : IFakeAIProcessingModel
    {
        private readonly InputFilterModel _inputFilterModel;
        private readonly MoodIdentifierModel _moodIdentifierModel;
        private readonly NounCheckerModel _nounCheckerModel;
        private readonly PresetCheckerModel _presetCheckerModel;
        private readonly IFakeAIMessageProcessorModel _fakeAICalculationModel;
        private readonly IFakeAIRetrieverModel _fakeAIRetrieverModel;
        private string newMessage;
        private int messageGroup;
        private bool includesNoun;
        private string processedMessage;
        int min; int max;

        public FakeAIProccessingModel(InputFilterModel inputFilterModel, MoodIdentifierModel moodIdentifierModel, NounCheckerModel nounCheckerModel, PresetCheckerModel presetCheckerModel, IFakeAIMessageProcessorModel fakeAICalculation, IFakeAIRetrieverModel fakeAIRetrieverModel)
        {
            _inputFilterModel = inputFilterModel;
            _moodIdentifierModel = moodIdentifierModel;
            _nounCheckerModel = nounCheckerModel;
            _presetCheckerModel = presetCheckerModel;
            _fakeAICalculationModel = fakeAICalculation;
            _fakeAIRetrieverModel = fakeAIRetrieverModel;
        }

        public string? DetectKeyWord(string message)
        {
            //Filters out profanity from the user's message
            newMessage = _inputFilterModel.DetectKeyWord(message);
            if (newMessage == "Filtered")
            {
                return newMessage;
            }

            //Checks for any pre-set phrases
            newMessage = _presetCheckerModel.DetectKeyWord(message);
            if (newMessage != null)
            {
                return newMessage;
            }

            //Detects the mood of the message
            newMessage = _moodIdentifierModel.DetectKeyWord(message);
            switch (newMessage)
            {
                case "happy":
                    messageGroup = 1;
                    break;
                case "angry":
                    messageGroup = 2;
                    break;
                case "sad":
                    messageGroup = 3;
                    break;
                case "confused":
                    messageGroup = 4;
                    break;
                default:
                    messageGroup = 5;
                    break;
            }

            // Checks if there is a noun within the message
            newMessage = _nounCheckerModel.DetectKeyWord(message);
            if (newMessage != null)
            {
                includesNoun = true;
            }
            else
            {
                includesNoun = false;
            }

            // generates the range to retrieve the fake message
            var output = _fakeAICalculationModel.proccessMessage(messageGroup, includesNoun);
            min = output.min;
            max = output.max;

            // Retrieves the fake message
            processedMessage = _fakeAIRetrieverModel.retrieveMessage(min, max);

            // replaces the noun the message if included
            if (includesNoun)
                processedMessage = processedMessage.Replace("{noun}", newMessage);

            return processedMessage;
        }
    }
}