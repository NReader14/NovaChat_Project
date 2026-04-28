namespace NovaChat.Model.Interfaces
{
    public interface ITimeCalculatorModel
    {
        DateTime CalculateTime();
        void SetOffset(string offsetType);

    }
}
