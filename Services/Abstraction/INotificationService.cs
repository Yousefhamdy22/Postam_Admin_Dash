namespace Admin_Dash.Services.Abstraction
{
    public interface INotificationService
    {
        void ShowSuccess(string message);
        void ShowError(string message);
        void ShowInfo(string message);
        void ShowWarning(string message);
        event Action<string, NotificationType> OnShow;
    }

    public enum NotificationType
    {
        Success,
        Error,
        Info,
        Warning
    }
}