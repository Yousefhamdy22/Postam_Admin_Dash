namespace Admin_Dash.Services.Abstraction
{
    public interface IModalService
    {
        Task<bool> ShowConfirmationAsync(string title, string message);
        event Func<string, string, Task<bool>> OnShowConfirmation;
    }
}