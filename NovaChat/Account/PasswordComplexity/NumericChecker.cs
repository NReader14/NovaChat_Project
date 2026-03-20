using System;

namespace NovaChat.Account.PasswordComplexity;

public class NumericChecker : IChecker<string>
{
    public bool Check(string val)
    {
        // TODO: Implement
        if (val.Any(c => char.IsDigit(c)))
        {
            return true;
        }
        else
        {
            return false;
        }
    }
}
