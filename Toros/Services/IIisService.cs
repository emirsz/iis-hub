using Toros.Models;

namespace Toros.Services
{
        public interface IIisService
        {
            List<IisAppViewModel> GetIisApplications();
            bool RecycleAppPool(string appPoolName, string userName);
            bool ToggleAppPoolState(string appPoolName, string userName);
            PoolAdvancedSettingsViewModel GetPoolAdvancedSettings(string poolName);
            AppFeaturesViewModel GetAppFeatures(string siteName, string appPath);

    }
    }