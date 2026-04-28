// Author Zoe Gough 
using System;
using NovaChat.Controllers.Interfaces;

namespace NovaChat.Controllers.Checkers;

public class LowercaseChecker : IChecker<string> // checks if there is at least one lowercase character in the string
{
    public bool Check(string val)
    {

            if (val.All(c => !char.IsLower(c))) // if there are no lowercase characters, return false
        {
                return false;
            }
            else
            {
                return true;
            }
        
    }
}
