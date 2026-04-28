namespace NovaChat.Controllers.Interfaces
{
    public interface ISubmitResetEmail : IDialogViewModel
    {
        String Email { get; set; }
        bool IsOpen { get; }
        
        void SubmitResetEmail();
    }
}
