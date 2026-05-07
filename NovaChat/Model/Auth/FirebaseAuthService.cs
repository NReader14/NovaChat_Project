// Author: Connor Hay
using FirebaseAdmin.Auth;
using NovaChat.Model.Interfaces;

namespace NovaChat.Model.Auth;

// For direct communication with the Firebase Auth API
public class FirebaseAuthService : IAuthResetPasswordService, IAuthLoginService, IAuthRegisterService
{
    private FirebaseAuth _service;

    public FirebaseAuthService(FirebaseAuth service)
    {
        _service = service;
    }

    public Task ResetPassword(string email)
    {
        throw new NotImplementedException();
    }

    public Task Login(string username, string password)
    {
        throw new NotImplementedException();
    }

    public Task Register(string username, string password)
    {
        throw new NotImplementedException();
    }
}