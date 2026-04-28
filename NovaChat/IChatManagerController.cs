namespace NovaChat
{
    public interface IChatManagerController
    {
        
        //mangement of the session and the users in the chat
        bool JoinChat(UserAccountModel user);
        void LeaveChat(UserAccountModel user);

        //tracks users online status and the chat history
        List<UserAccountModel> GetOnlineUsers();

        }

}

