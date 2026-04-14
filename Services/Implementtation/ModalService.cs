using Admin_Dash.Services.Abstraction;

namespace Admin_Dash.Services.Implementtation
{
    public class ModalService : IModalService
    {
        public event Func<string, string, Task<bool>> OnShowConfirmation;

        public async Task<bool> ShowConfirmationAsync(string title, string message)
        {
            if (OnShowConfirmation != null)
            {
                return await OnShowConfirmation.Invoke(title, message);
            }
            return false;
        }
    }
}