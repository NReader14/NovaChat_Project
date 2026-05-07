namespace NovaChat
{
    public class UserAccountModel
    {
        //identifier from the dataspace 
        public string UserId { get; set; } = string.Empty;

        //public profile information of user 
        public string UserName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Bio { get; set; } = string.Empty; 
        public string JobTitle {  get; set; } = string.Empty; //includes student, developer, lecturer, builder,etc

        //tracking status of user 
        public bool IsOnline { get; set; } = false;

        //Time that the user has joined the application. 
        public DateTime JoinedDate { get; set; } = DateTime.Now;
        public string Role { get; internal set; }
        public bool IsActive { get; internal set; }
        public string job { get; set; }
    }
}
