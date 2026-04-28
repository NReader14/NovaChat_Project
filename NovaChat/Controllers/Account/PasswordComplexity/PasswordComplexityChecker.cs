using System;
using NovaChat.Account.PasswordComplexity;
using NovaChat.Controllers.Interfaces;

namespace NovaChat.Controllers.Account.PasswordComplexity;

public class PasswordComplexityChecker : NovaChat.Account.PasswordComplexity.IChecker<string>
{
    public bool Check(string val) // checks if the password meets the complexity requirements (length, uppercase, lowercase, numeric, special character)
    {
      bool complexityStatus =false;
        NovaChat.Account.PasswordComplexity.IChecker<string>[] checkers = new NovaChat.Account.PasswordComplexity.IChecker<string>[]
        {
            new LengthChecker(),
            new UppercaseChecker(),
            new LowercaseChecker(),
            new NumericChecker(),
            new SpecialChecker()
        };
        return complexityStatus = checkers.All(checker => checker.Check(val)); // if all checkers return true, then the password meets the complexity requirements

    }
}
