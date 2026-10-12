namespace Toros.Models
{
    public class DashboardViewModel
    {
        public string MachineName { get; set; } = string.Empty;
        public string HostName { get; set; } = string.Empty;
        public string CurrentAppPool { get; set; } = string.Empty;
        public List<IisAppViewModel> Applications { get; set; } = new();
        public bool CanRecycleAppPools { get; set; }
        public bool CanToggleAppPoolsState { get; set; }
    }
}
