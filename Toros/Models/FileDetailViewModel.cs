namespace Toros.Models
{
    public class FileDetailViewModel
    {
        public string Title { get; set; } = string.Empty;
        public string PhysicalPath { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty; // Config dosyaları için
        public List<BinFileInfo> BinFiles { get; set; } = new(); //Dll listesi için
        public bool IsBinFolder { get; set; }
    }

    public class BinFileInfo
    {
        public string Name { get; set; } = string.Empty;
        public string LastWriteTime { get; set; } = string.Empty;
        public string SizeKb { get; set; } = string.Empty;
    }
}
