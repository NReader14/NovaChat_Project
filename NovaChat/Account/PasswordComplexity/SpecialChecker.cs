using System;

namespace NovaChat.Account.PasswordComplexity;

public class SpecialChecker : IChecker<string> // checks if there is at least one special character in the string
{
    public bool Check(string val)
    {
        // TODO: Implement
        if (val.Any(c => char.IsSymbol(c)) || (val.Any(c => char.IsPunctuation(c)))) // if there is at least one special character, return true
        {
            return true;
        }
        else
        {
            return false;
        }
    }
}
