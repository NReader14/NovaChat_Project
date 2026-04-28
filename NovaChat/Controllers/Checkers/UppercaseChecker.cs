// Author Zoe Gough 
using System;
using NovaChat.Controllers.Interfaces;

namespace NovaChat.Controllers.Checkers;

public class UppercaseChecker : IChecker<string> // checks if there is at least one uppercase character in the string
{
    public bool Check(string val)
    {
        
            
            if (val.All(c => !char.IsUpper(c))) // if there are no uppercase characters, return false
        {
                return false;
            }
            else
            {
                return true;
            }
        
    }
}
