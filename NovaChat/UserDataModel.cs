namespace NovaChat
{
    // users information that is required for the application to work. 
    public class UserDataModel
    {
        public int Id { get; set; }
        public string Email { get; set; }
        public string Name { get; set; }
        public string Password { get; set; }
        public string UserName { get; set; } = string.Empty;
    }
}
