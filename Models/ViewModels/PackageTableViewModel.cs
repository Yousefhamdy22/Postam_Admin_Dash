using Domian.Entities.Packages;

namespace Admin_Dash.Models.ViewModels
{
    public class PackageTableViewModel
    {
        public Guid Id { get; set; }
        public string TrackingNumber { get; set; } = string.Empty;
        public string CustomerName { get; set; } = string.Empty;
        public string CustomerCode { get; set; } = string.Empty;
        public string SenderName { get; set; } = string.Empty;
        public PackageStatus Status { get; set; }
        public decimal? ActualWeightKg { get; set; }
        public DateTime? ArrivalDate { get; set; }
        public bool IsSelected { get; set; }
    }
}
