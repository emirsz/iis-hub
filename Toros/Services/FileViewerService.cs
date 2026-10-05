using Toros.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Linq;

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

            if (string.IsNullOrWhiteSpace(physicalPath))
            {
                targetDir = @"C:\logs\Toros";
            }
            else
            {
                if (!Directory.Exists(physicalPath))
                {
                    model.ErrorMessage = "Uygulama fiziksel dizini bulunamadı.";
                    return model;
                }

                // log4net.config içindeki file value okunur
                targetDir = ResolveLogDirectoryFromLog4NetConfig(physicalPath)
                            ?? Path.Combine(physicalPath, "logs");

                if (!Directory.Exists(targetDir))
                {
                    var upperCaseLogs = Path.Combine(physicalPath, "Logs");

                    if (Directory.Exists(upperCaseLogs))
                        targetDir = upperCaseLogs;
                }

                if (!Directory.Exists(targetDir))
                {
                    model.DirectoryPath = targetDir;
                    model.ErrorMessage =
                        "log4net.config içinde geçerli bir log dosyası yolu bulunamadı.";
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
                                               f.Name.Contains(".log", StringComparison.OrdinalIgnoreCase))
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

                    model.LogLines = lines
                        .TakeLast(100)
                        .Reverse()
                        .ToList();
                }
            }
            catch (Exception ex)
            {
                model.ErrorMessage = $"Log dosyaları okunurken hata: {ex.Message}";
            }

            return model;
        }

        public static string? ResolveLogDirectoryFromLog4NetConfig(string physicalPath)
        {
            var configPath = Path.Combine(physicalPath, "log4net.config");

            if (!File.Exists(configPath))
                return null;

            try
            {
                var document = XDocument.Load(configPath);

                // <file value="logs/application.log" />
                var fileValue = document
            .Descendants()
            .FirstOrDefault(x =>
                x.Name.LocalName.Equals("file", StringComparison.OrdinalIgnoreCase))
            ?.Attribute("value")
            ?.Value;

                // <param name="File" value="logs/application.log" />
                if (string.IsNullOrWhiteSpace(fileValue))
                {
                    fileValue = document
                        .Descendants()
                        .Where(x => x.Name.LocalName.Equals("param", StringComparison.OrdinalIgnoreCase))
                        .FirstOrDefault(x =>
                            string.Equals(
                                x.Attribute("name")?.Value,
                                "File",
                                StringComparison.OrdinalIgnoreCase))
                        ?.Attribute("value")
                        ?.Value;
                }

                if (string.IsNullOrWhiteSpace(fileValue))
                    return null;

                fileValue = Environment.ExpandEnvironmentVariables(fileValue.Trim());

                fileValue = fileValue.Replace(
                    "${basedir}",
                    physicalPath,
                    StringComparison.OrdinalIgnoreCase);

                if (Path.IsPathRooted(fileValue))
                    return Path.GetDirectoryName(fileValue);
                
                var fullLogPath = Path.GetFullPath(
                    Path.Combine(physicalPath, fileValue));

                return Path.GetDirectoryName(fullLogPath);
            }
            catch
            {
                return null;
            }
        }

    }
}