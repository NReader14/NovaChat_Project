using System;

namespace NovaChat.Account.PasswordComplexity;

public class UppercaseChecker : IChecker<string>
{
    public bool Check(string val)
    {
        
            // TODO: Implement
            if (val.All(c => !char.IsUpper(c)))
            {
                return false;
            }
            else
            {
                return true;
            }
        
    }
}
