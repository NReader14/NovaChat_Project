// Author: Connor Hay
namespace NovaChat.Model.Account;

// Model data class for the User
public class UserModel
{
    private string _name;
    private DateTime _dob;
    private string _address;
    private string _email;

    public string Name
    {
        get => _name;
        private set => _name = value;
    }

    public DateTime Dob
    {
        get => _dob;
        set => _dob = value;
    }
    
    public string Address 
    {
        get => _address;
        set => _address = value;
    }

    public string Email
    {
        get => _email;
        private set => _email = value;
    }

    public UserModel(string name, string address, DateTime dob, string email)
    {
        _name = name;
        _address = address;
        _dob = dob;
        _email = email;
    }
}