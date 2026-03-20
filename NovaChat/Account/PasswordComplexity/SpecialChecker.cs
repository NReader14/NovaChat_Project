using System;

namespace NovaChat.Account.PasswordComplexity;

public class SpecialChecker : IChecker<string>
{
    public bool Check(string val)
    {
        // TODO: Implement
        if (val.Any(c => char.IsSymbol(c)) || (val.Any(c => char.IsPunctuation(c))))
        {
            return true;
        }
        else
        {
            return false;
        }
    }
}
