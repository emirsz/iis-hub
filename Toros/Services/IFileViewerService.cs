using Toros.Models;

namespace Toros.Services
{
    public interface IFileViewerService
    {
        FileDetailViewModel GetConfigFileContent(string filePath, string fileType);
        FileDetailViewModel GetBinFolderDetails(string binFolderPath);
        LogViewerViewModel GetApplicationLogs(string? physicalPath, string? selectedFile = null);
    }
}
