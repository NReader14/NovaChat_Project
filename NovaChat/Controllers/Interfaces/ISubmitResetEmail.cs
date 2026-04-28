namespace NovaChat.Controllers.Interfaces
{
    public interface ISubmitResetEmail : IDialogViewModel
    {
     public string Email { get; set; }
        bool IsOpen { get; }
        
        void SubmitResetEmail();
    }
}
