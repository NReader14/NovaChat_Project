using System;

namespace NovaChat.Account.PasswordComplexity;

public class LowercaseChecker : IChecker<string>
{
    public bool Check(string val)
    {

            if (val.All(c => !char.IsLower(c)))
            {
                return false;
            }
            else
            {
                return true;
            }
        
    }
}
