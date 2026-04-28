using System;
using NovaChat.Account.PasswordComplexity;
using NovaChat.Controllers.Interfaces;

namespace NovaChat.Controllers.Account.PasswordComplexity;

using NovaChat.Controllers.Checkers;
public class PasswordComplexityChecker : IChecker<string>
{
    public bool Check(string val) // checks if the password meets the complexity requirements (length, uppercase, lowercase, numeric, special character)
    {
      bool complexityStatus =false;
        IChecker<string>[] checkers = new IChecker<string>[]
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
