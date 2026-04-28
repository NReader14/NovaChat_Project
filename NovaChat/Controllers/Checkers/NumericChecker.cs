// Author Zoe Gough 
using System;
using NovaChat.Controllers.Interfaces;

namespace NovaChat.Controllers.Checkers;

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
