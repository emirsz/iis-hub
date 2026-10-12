using Microsoft.AspNetCore.Mvc;
using Toros.Models;
using Toros.Services;

namespace Toros.Controllers
{
    public class HomeController : Controller
    {
        private readonly IIisService _iisService;
        private readonly IFileViewerService _fileViewerService;
        private readonly IConfiguration _configuration;

        public HomeController(
            IIisService iisService, 
            IFileViewerService fileViewerService,
            IConfiguration configuration)
        {
            _iisService = iisService;
            _fileViewerService = fileViewerService;
            _configuration = configuration;
        }

        public IActionResult Index()
        {
            var model = new DashboardViewModel
            {
                MachineName = HttpContext?.User?.Identity?.Name ?? Environment.MachineName,
                HostName = Request.Host.Value ?? string.Empty,
                CurrentAppPool = Environment.GetEnvironmentVariable("APP_POOL_ID") ?? string.Empty,
                Applications = _iisService.GetIisApplications(),
                CanRecycleAppPools =
                    _configuration.GetValue<bool>("appsettings:RecycleIsVisible"),
                CanToggleAppPoolsState =
                    _configuration.GetValue<bool>("appsettings:ToggleIsVisible")
            };
            return View(model);
        }

        [HttpPost]
        public IActionResult RecycleAppPool([FromBody] string poolName)
        {
            if(!_configuration.GetValue<bool>("appsettings:RecycleIsVisible"))
                return StatusCode(StatusCodes.Status403Forbidden,
                    new { success = false, message = "Recycle işlemi devre dışı." });

            var userName = GetUserName();
            bool result = _iisService.RecycleAppPool(poolName, userName);
            return Json(new { success = result, message = result ? $"{poolName} başarıyla recycle edildi." : "İşlem Başarısız." });
        }

        [HttpPost]
        public IActionResult ToggleAppPoolState([FromBody] string poolName)
        {
            if (!_configuration.GetValue<bool>("appsettings:ToggleIsVisible"))
                return StatusCode(StatusCodes.Status403Forbidden,
                    new { success = false, message = "Start/Stop işlemi devre dışı." });

            var currentPool = Environment.GetEnvironmentVariable("APP_POOL_ID");
            if (!string.IsNullOrWhiteSpace(currentPool) &&
                string.Equals(
                poolName,
                currentPool,
                StringComparison.OrdinalIgnoreCase))
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Uygulamanın kendi Application Pool'u durdurulamaz."
                });
            }
            var userName = GetUserName();
            bool result = _iisService.ToggleAppPoolState(poolName, userName);
            return Json(new
            {
                success = result,
                message = result
                ? "Pool durumu değiştirildi."
                : "İşlem Başarısız."
            });
        }

        private string GetUserName()
        {
            return HttpContext?.User?.Identity?.Name ?? Environment.UserName;
        }

        // Modal içine yüklenecek HTML içeriği
        [HttpGet]
        public IActionResult ViewConfigFile(string path, string type)
        {
            var model = _fileViewerService.GetConfigFileContent(path, type);
            return PartialView("_FileDetailModal", model);
        }

        [HttpGet]
        public IActionResult ViewBinFolder(string path)
        {
            var model = _fileViewerService.GetBinFolderDetails(path);
            return PartialView("_FileDetailModal", model);
        }

        [HttpGet]
        public IActionResult ViewPoolSettings(string poolName)
        {
            var model = _iisService.GetPoolAdvancedSettings(poolName);
            return PartialView("_PoolSettingsModal", model);
        }

        [HttpGet]
        public IActionResult ViewAppFeatures(string siteName, string appPath)
        {
            var model = _iisService.GetAppFeatures(siteName, appPath);
            return PartialView("_AppFeaturesModal", model);
        }

        [HttpGet]
        public IActionResult ViewLogs(string physicalPath, string? fileName = null)
        {
            var model = _fileViewerService.GetApplicationLogs(physicalPath, fileName);
            return PartialView("_LogViewerModal", model);
        }
    }
}