using Toros.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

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

        public LogViewerViewModel GetApplicationLogs(string? physicalPath, string? selectedFile = null)
        {
            var model = new LogViewerViewModel();

            string targetDir;

            // 1. Parametre boş geldiyse (üstteki Log Viewer kartından tıklandıysa) log4net'in yolunu aç:
            if (string.IsNullOrWhiteSpace(physicalPath))
            {
                targetDir = @"C:\logs\Toros";
            }
            else
            {
                // Tablodaki satırdan tıklandıysa uygulamanın fiziksel dizinindeki logs klasörünü hedefle:
                if (!Directory.Exists(physicalPath))
                {
                    model.ErrorMessage = "Uygulama fiziksel dizini bulunamadı.";
                    return model;
                }

                string appLogs = Path.Combine(physicalPath, "logs");
                if (!Directory.Exists(appLogs))
                {
                    appLogs = Path.Combine(physicalPath, "Logs");
                }

                if (!Directory.Exists(appLogs))
                {
                    model.DirectoryPath = Path.Combine(physicalPath, "logs");
                    model.ErrorMessage = "Bu uygulamaya ait bir 'logs' klasörü bulunamadı.";
                    return model;
                }

                targetDir = appLogs;
            }

            if (!Directory.Exists(targetDir))
            {
                try
                {
                    Directory.CreateDirectory(targetDir);
                }
                catch
                {
                    model.DirectoryPath = targetDir;
                    model.ErrorMessage = "Hedef log dizini bulunamadı veya oluşturulamadı.";
                    return model;
                }
            }

            model.DirectoryPath = targetDir;

            try
            {
                var dirInfo = new DirectoryInfo(targetDir);
                var files = dirInfo.GetFiles("*.*", SearchOption.TopDirectoryOnly)
                                   .Where(f => f.Extension.Equals(".log", StringComparison.OrdinalIgnoreCase) ||
                                               f.Extension.Equals(".txt", StringComparison.OrdinalIgnoreCase) ||
                                               f.Name.Contains(".log")) // log4net rolling dosyaları için (örn: Toros.log20260929)
                                   .OrderByDescending(f => f.LastWriteTime)
                                   .Select(f => new LogFileInfo
                                   {
                                       FileName = f.Name,
                                       FullPath = f.FullName,
                                       FileSizeBytes = f.Length,
                                       LastModified = f.LastWriteTime
                                   }).ToList();

                model.Files = files;

                if (files.Count == 0)
                {
                    model.ErrorMessage = "Klasörde henüz .log veya .txt uzantılı dosya bulunmuyor.";
                    return model;
                }

                var activeFile = string.IsNullOrEmpty(selectedFile)
                    ? files.FirstOrDefault()
                    : files.FirstOrDefault(f => f.FileName.Equals(selectedFile, StringComparison.OrdinalIgnoreCase));

                if (activeFile != null && File.Exists(activeFile.FullPath))
                {
                    model.SelectedFileName = activeFile.FileName;
                    model.SelectedFilePath = activeFile.FullPath;

                    using var fs = new FileStream(activeFile.FullPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
                    using var reader = new StreamReader(fs);

                    var lines = new List<string>();
                    while (!reader.EndOfStream)
                    {
                        var line = reader.ReadLine();
                        if (!string.IsNullOrWhiteSpace(line))
                            lines.Add(line);
                    }

                    model.LogLines = lines.TakeLast(100).ToList();
                }
            }
            catch (Exception ex)
            {
                model.ErrorMessage = $"Log dosyaları okunurken hata: {ex.Message}";
            }

            return model;
        }
        //public LogViewerViewModel GetApplicationLogs(string physicalPath, string? selectedFile = null)
        //{
        //    var model = new LogViewerViewModel();

        //    if (string.IsNullOrWhiteSpace(physicalPath) || !Directory.Exists(physicalPath))
        //    {
        //        model.ErrorMessage = "Uygulama fiziksel dizini bulunamadı.";
        //        return model;
        //    }

        //    // Uygulamanın kök dizinindeki logs klasörü (örn: C:\inetpub\wwwroot\AppPool\logs)
        //    string targetDir = Path.Combine(physicalPath, "logs");
        //    if (!Directory.Exists(targetDir))
        //    {
        //        // Küçük/büyük harf veya alternatif isimlendirmeler için
        //        targetDir = Path.Combine(physicalPath, "Logs");
        //    }
        //    if (!Directory.Exists(targetDir))
        //    {
        //        model.DirectoryPath = Path.Combine(physicalPath, "logs");
        //        model.ErrorMessage = "Bu uygulamaya ait bir 'logs' klasörü bulunamadı.";
        //        return model;
        //    }

        //    model.DirectoryPath = targetDir;

        //    try
        //    {
        //        var dirInfo = new DirectoryInfo(targetDir);
        //        var files = dirInfo.GetFiles("*.*", SearchOption.TopDirectoryOnly)
        //                           .Where(f => f.Extension.Equals(".log", StringComparison.OrdinalIgnoreCase) ||
        //                                       f.Extension.Equals(".txt", StringComparison.OrdinalIgnoreCase))
        //                           .OrderByDescending(f => f.LastWriteTime)
        //                           .Select(f => new LogFileInfo
        //                           {
        //                               FileName = f.Name,
        //                               FullPath = f.FullName,
        //                               FileSizeBytes = f.Length,
        //                               LastModified = f.LastWriteTime
        //                           }).ToList();

        //        model.Files = files;

        //        var activeFile = string.IsNullOrEmpty(selectedFile)
        //            ? files.FirstOrDefault()
        //            : files.FirstOrDefault(f => f.FileName.Equals(selectedFile, StringComparison.OrdinalIgnoreCase));

        //        if (activeFile != null && File.Exists(activeFile.FullPath))
        //        {
        //            model.SelectedFileName = activeFile.FileName;
        //            model.SelectedFilePath = activeFile.FullPath;

        //            using var fs = new FileStream(activeFile.FullPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
        //            using var reader = new StreamReader(fs);

        //            var lines = new List<string>();
        //            while (!reader.EndOfStream)
        //            {
        //                var line = reader.ReadLine();
        //                if (!string.IsNullOrWhiteSpace(line))
        //                    lines.Add(line);
        //            }

        //            model.LogLines = lines.TakeLast(100).ToList();
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        model.ErrorMessage = $"Log dosyaları okunurken hata: {ex.Message}";
        //    }

        //    return model;
        //}
    }
}