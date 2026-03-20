using System;

namespace NovaChat.Account.PasswordComplexity;

public class PasswordComplexityChecker : IChecker<string>
{
    public bool Check(string val)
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
        return complexityStatus = checkers.All(checker => checker.Check(val));

    }
}
