// Author Zoe Gough 
using System;
using NovaChat.Controllers.Interfaces;
namespace NovaChat.Controllers.Checkers;

public class LengthChecker : IChecker<string> // checks if the string is at least 8 characters long
{
    public bool Check(string val)
    {
        if (val.Length >= 8) // if the string is at least 8 characters long, return true
        {
            return true;
        }
        else
        {
            return false;
        }
    }
}
