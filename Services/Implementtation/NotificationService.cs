using Admin_Dash.Services.Abstraction;

namespace Admin_Dash.Services.Implementtation
{
    public class NotificationService : INotificationService
    {
        public event Action<string, NotificationType> OnShow;

        public void ShowSuccess(string message)
        {
            OnShow?.Invoke(message, NotificationType.Success);
        }

        public void ShowError(string message)
        {
            OnShow?.Invoke(message, NotificationType.Error);
        }

        public void ShowInfo(string message)
        {
            OnShow?.Invoke(message, NotificationType.Info);
        }

        public void ShowWarning(string message)
        {
            OnShow?.Invoke(message, NotificationType.Warning);
        }
    }
}