using NovaChat.Model.Interfaces;
using System.ComponentModel.DataAnnotations;

namespace NovaChat.Model.FakeAIProccessing
{
    public class FakeAICalculationModel : IFakeAIMessageProcessorModel
    {

public (int max, int min) proccessMessage(int messageGroup, bool includesNoun)
        {
            // Happy Message Range
            if (messageGroup == 1)
            {
                if (includesNoun)
                {
                    return (0, 2);
                }
                else
                {
                    return (3, 5);
                }
            }
            // Angry Message Range
            else if (messageGroup == 2)
            {
                if (includesNoun)
                {
                    return (6, 8);
                }
                else
                {
                    return (9, 11);
                }

            }
            // Sad Message Range 
            else if (messageGroup == 3)
            {
                if (includesNoun)
                {
                    return (12, 14);
                }
                else
                {
                    return (15, 17);
                }

            }
            // Confused Message Range
            else if ( messageGroup == 4)
            {
                if (includesNoun)
                {
                    return (18, 20);
                }
                else
                {
                    return (21, 23);
                }

            }
            //Default
                return (0, 0); 
        }
    }
}

