namespace Admin_Dash.Models.ViewModels
{
    public class MenuItem
    {
        public string Text { get; set; }
        public string Url { get; set; }
        public string Icon { get; set; }
        public bool IsActive { get; set; }
        public List<MenuItem> SubItems { get; set; } = new();
    }
}