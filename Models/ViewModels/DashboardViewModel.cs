namespace Admin_Dash.Models.ViewModels
{
    public class DashboardViewModel
    {
        public int TotalPackages { get; set; }
        public int TotalShipments { get; set; }
        public decimal RevenueThisMonth { get; set; }
        public int PendingActions { get; set; }
        public List<RecentActivityItem> RecentActivity { get; set; } = new();
    }

    public class RecentActivityItem
    {
        public string Description { get; set; }
        public DateTime Timestamp { get; set; }
        public string Icon { get; set; }
    }
}