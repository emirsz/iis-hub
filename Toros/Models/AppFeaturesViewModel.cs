namespace Toros.Models
{

    public class HeaderItem
    {
        public string Name { get; set; } = string.Empty;
        public string Value { get; set; } = string.Empty;
        public string EntryType { get; set; } = string.Empty;
    }

    public class AuthItem
    {
        public string Name { get; set; } = string.Empty;
        public bool isEnabled { get; set; }
        public string ResponseType { get; set; } = string.Empty;
    }
    public class AppFeaturesViewModel
    {
        public string SiteName { get; set; } = string.Empty;
        public string AppPath { get; set; } = string.Empty;
        public List<HeaderItem> Headers { get; set; } = new();
        public List<AuthItem> Auths { get; set; } = new();
    }
}