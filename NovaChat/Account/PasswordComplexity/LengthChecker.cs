using System;
namespace NovaChat.Account.PasswordComplexity;

public class LengthChecker : IChecker<string>
{
    public bool Check(string val)
    {
        if (val.Length >= 8)
        {
            return true;
        }
        else
        {
            return false;
        }
    }
}
