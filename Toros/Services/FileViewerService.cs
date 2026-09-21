using Toros.Models;

namespace Toros.Services
{
    public class FileViewerService : IFileViewerService
    {
        public FileDetailViewModel GetConfigFileContent(string filePath, string fileType)
        {
            var model = new FileDetailViewModel
            {
                Title = $"{fileType} İçeriği",
                PhysicalPath = filePath,
                IsBinFolder = false
            };

            if (!File.Exists(filePath))
            {
                model.Content = "Belirtilen yolda dosya bulunamadı.";
                return model;
            }

            try
            {
                model.Content = File.ReadAllText(filePath);
            }
            catch (Exception ex)
            {
                model.Content = $"Dosya okunurken hata oluştu: {ex.Message}";
            }

            return model;
        }

        public FileDetailViewModel GetBinFolderDetails(string binFolderPath)
        {
            var model = new FileDetailViewModel
            {
                Title = "bin Klasörü Dosya Listesi",
                PhysicalPath = binFolderPath,
                IsBinFolder = true
            };

            if (!Directory.Exists(binFolderPath))
            {
                return model;
            }

            try
            {
                var dir = new DirectoryInfo(binFolderPath);
                var files = dir.GetFiles("*.*");

                foreach (var file in files)
                {
                    model.BinFiles.Add(new BinFileInfo
                    {
                        Name = file.Name,
                        LastWriteTime = file.LastWriteTime.ToString("dd.MM.yyyy HH:mm:ss"),
                        SizeKb = $"{(file.Length / 1024.0):N1} KB"
                    });
                }
            }
            catch
            {
                // Okuma yetkisi yoksa veya erişim engellendiyse boş liste döner
            }

            return model;
        }
    }
}