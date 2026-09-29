using System;
using System.Collections.Generic;

namespace Toros.Models
{
    public class LogFileInfo
    {
        public string FileName { get; set; } = string.Empty;
        public string FullPath { get; set; } = string.Empty; // <-- CS0117'yi çözer
        public long FileSizeBytes { get; set; }
        public DateTime LastModified { get; set; }
    }

    public class LogViewerViewModel
    {
        public string DirectoryPath { get; set; } = string.Empty;
        public List<LogFileInfo> Files { get; set; } = new();
        public string? SelectedFileName { get; set; }
        public string? SelectedFilePath { get; set; } // <-- CS1061'i çözer
        public List<string> LogLines { get; set; } = new();
        public string? ErrorMessage { get; set; }
    }
}