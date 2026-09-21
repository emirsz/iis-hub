using Microsoft.Web.Administration;
using Toros.Models;

namespace Toros.Services
{
    public class IisService : IIisService
    {
        public List<IisAppViewModel> GetIisApplications()
        {
            var list = new List<IisAppViewModel>();

            using (ServerManager sm = new ServerManager())
            {
                var appPools = sm.ApplicationPools;

                foreach (var site in sm.Sites)
                {
                    foreach (var app in site.Applications)
                    {
                        var pool = appPools[app.ApplicationPoolName];
                        string poolState = pool != null ? pool.State.ToString() : "Bilinmiyor";

                        // Fiziksel disk yolunu çözümle
                        string physicalPath = app.VirtualDirectories[0].PhysicalPath
                            .Replace("%SystemDrive%", "C:");

                        string webConfig = Path.Combine(physicalPath, "web.config");
                        string logConfig = Path.Combine(physicalPath, "log4net.config");
                        string binFolder = Path.Combine(physicalPath, "bin");

                        list.Add(new IisAppViewModel
                        {
                            SiteName = site.Name,
                            AppPath = app.Path,
                            AppPoolName = app.ApplicationPoolName,
                            PoolState = poolState,
                            HasWebConfig = File.Exists(webConfig),
                            WebConfigPath = webConfig,
                            HasLog4NetConfig = File.Exists(logConfig),
                            Log4NetConfigPath = logConfig,
                            HasBinFolder = Directory.Exists(binFolder),
                            BinFolderPath = binFolder
                        });
                    }
                }
            }

            return list;
        }

        public bool RecycleAppPool(string poolName)
        {
            try
            {
                using (ServerManager sm = new ServerManager())
                {
                    var pool = sm.ApplicationPools[poolName];
                    if (pool == null) return false;

                    pool.Recycle();
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }

        public bool ToggleAppPoolState(string poolName)
        {
            try
            {
                using (ServerManager sm = new ServerManager())
                {
                    var pool = sm.ApplicationPools[poolName];
                    if (pool == null) return false;

                    if (pool.State == ObjectState.Started)
                        pool.Stop();
                    else if (pool.State == ObjectState.Stopped)
                        pool.Start();

                    return true;
                }
            }
            catch
            {
                return false;
            }
        }
    }
}