using Toros.Models;

namespace Toros.Services
{
        public interface IIisService
        {
            List<IisAppViewModel> GetIisApplications();
            bool RecycleAppPool(string appPoolName);
            bool ToggleAppPoolState(string appPoolName);
            PoolAdvancedSettingsViewModel GetPoolAdvancedSettings(string poolName);
            AppFeaturesViewModel GetAppFeatures(string siteName, string appPath);

    }
    }