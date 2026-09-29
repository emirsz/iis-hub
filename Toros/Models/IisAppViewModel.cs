namespace Toros.Models
{
    public class IisAppViewModel
    {
        public string SiteName { get; set; } = string.Empty;
        public string AppPath { get; set; } = string.Empty;
        public string AppPoolName { get; set; } = string.Empty;
        public string PoolState { get; set; } = string.Empty;
        public string PipelineMode { get; set; } = string.Empty;

        // Dosya / Dizin Varlığı
        public bool HasWebConfig { get; set; }
        public string WebConfigPath { get; set; } = string.Empty;

        public bool HasLog4NetConfig { get; set; }
        public string Log4NetConfigPath { get; set; } = string.Empty;

        public bool HasAppSettings { get; set; }
        public string AppSettingsPath { get; set; } = string.Empty;

        public bool HasBinFolder { get; set; }
        public string BinFolderPath { get; set; } = string.Empty;
        public string PhysicalPath { get; set; } = string.Empty;
        public bool HasLogsFolder { get; set; }
    }
}
