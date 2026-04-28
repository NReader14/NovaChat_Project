namespace NovaChat
{
    public class StubUserAccountModel
    {
        //Stub implementation of UserAccountModel if passes 
        public static UserAccountModel CreateStandardUser()
        {
            return new UserAccountModel
            {
                UserId = "12345",
                Email = "Testing@Novachat.com",
                IsActive = true,
                UserName = "TestUser",
                Bio = "This is a test user account for NovaChat.",

            };

        }

    // Stub implementation of UserAccountModel if fails 
    public static UserAccountModel CreateStandardUser2()
        { return new UserAccountModel
        {
            UserId = "12345",
            Email = "TestingNovachat.com", // Invalid email format (missing '@')
            IsActive = false, //This will trigger a inactive logic
            UserName = "TestUser",
            Bio = "This is a test user account for NovaChat.",
            Role = "StandardUser"
        };
        }

    }
}
