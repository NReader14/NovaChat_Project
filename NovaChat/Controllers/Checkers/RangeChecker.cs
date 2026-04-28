// Author Zoe Gough 
using NovaChat.Controllers.Interfaces;

namespace NovaChat.Controllers.Checkers
{
    public class RangeChecker : IChecker<int>
    {
        public bool Check(int val)
        {
            if (val >= 50 && val <= 100)
            {
                return true;
            }
            return false;
        }
    }
}
