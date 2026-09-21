using Microsoft.AspNetCore.Mvc;
using Toros.Models;
using Toros.Services;

namespace Toros.Controllers
{
    public class HomeController : Controller
    {
        private readonly IIisService _iisService;
        private readonly IFileViewerService _fileViewerService;

        public HomeController(IIisService iisService, IFileViewerService fileViewerService)
        {
            _iisService = iisService;
            _fileViewerService = fileViewerService;
        }

        public IActionResult Index()
        {
            var data = _iisService.GetIisApplications();
            return View(data);
        }

        [HttpPost]
        public IActionResult RecycleAppPool([FromBody] string poolName)
        {
            bool result = _iisService.RecycleAppPool(poolName);
            return Json(new { success = result, message = result ? $"{poolName} başarıyla recycle edildi." : "İşlem Başarısız." });
        }

        [HttpPost]
        public IActionResult ToggleAppPoolState([FromBody] string poolName)
        {
            bool result = _iisService.ToggleAppPoolState(poolName);
            return Json(new { success = result, message = result ? "Pool durumu değiştirildi." : "İşlem Başarısız." });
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
    }
}