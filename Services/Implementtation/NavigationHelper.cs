using Microsoft.AspNetCore.Components;

namespace Admin_Dash.Services.Implementtation
{
    public class NavigationHelper
    {
        private readonly NavigationManager _navigationManager;

        public NavigationHelper(NavigationManager navigationManager)
        {
            _navigationManager = navigationManager;
        }

        public void NavigateTo(string url, bool forceLoad = false)
        {
            _navigationManager.NavigateTo(url, forceLoad);
        }

        public void NavigateToHome()
        {
            _navigationManager.NavigateTo("/");
        }

        public void NavigateToLogin()
        {
            _navigationManager.NavigateTo("/auth/login");
        }

        public string GetCurrentPath()
        {
            return _navigationManager.Uri;
        }
    }
}