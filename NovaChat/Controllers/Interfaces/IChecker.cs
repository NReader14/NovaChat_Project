namespace NovaChat.Controllers.Interfaces
{
    // TODO: Update UML Class Diagram to say IChecker instead of Checker
    public interface IChecker<T>
    {
        public bool Check(T val);
    }
}
