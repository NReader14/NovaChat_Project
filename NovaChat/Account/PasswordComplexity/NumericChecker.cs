using System;

namespace NovaChat.Account.PasswordComplexity;

public class NumericChecker : IChecker<string> // checks if there is at least one numeric character in the string
{
    public bool Check(string val)
    {
        // TODO: Implement
        if (val.Any(c => char.IsDigit(c))) // if there is at least one numeric character, return true
        {
            return true;
        }
        else
        {
            return false;
        }
    }
}
