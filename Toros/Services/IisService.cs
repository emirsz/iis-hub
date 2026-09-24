using Microsoft.Web.Administration;
using Toros.Models;
using Toros.Helpers;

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
                        string pipelineMode = pool != null ? pool.ManagedPipelineMode.ToString() : "-";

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
                            PipelineMode = pipelineMode,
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
        public PoolAdvancedSettingsViewModel GetPoolAdvancedSettings(string poolName)
        {
            var model = new PoolAdvancedSettingsViewModel { PoolName = poolName };

            try
            {
                using var sm = new ServerManager();
                var pool = sm.ApplicationPools[poolName];
                if (pool == null) return model;

                void ProcessAttributes(ConfigurationElement element, string prefix, List<PoolSettingItem> targetList, int indentLevel = 0)
                {
                    foreach (ConfigurationAttribute attr in element.Attributes)
                    {
                        // Şifreyi güvenlik sebebiyle atla
                        if (attr.Name.Equals("password", StringComparison.OrdinalIgnoreCase))
                            continue;

                        // fullKey: örn. processModel.idleTimeout
                        string fullKey = string.IsNullOrEmpty(prefix) ? attr.Name : $"{prefix}.{attr.Name}";

                        // Türkçe başlık varsa al, yoksa IIS'in ham adını göster
                        string label = AppPoolMetadata.DisplayNames.TryGetValue(fullKey, out var displayName)
                            ? displayName
                            : attr.Name;

                        // Formatlanmış değeri al (TimeSpan, Enum çevirileri vs.)
                        string formattedVal = AppPoolMetadata.FormatValue(fullKey, attr.Value)?.ToString() ?? "-";

                        targetList.Add(new PoolSettingItem
                        {
                            Name = label,
                            Value = formattedVal,
                            IndentLevel = indentLevel
                        });
                    }
                }

                // 1. (Genel) Özellikler
                var generalCat = new PoolSettingCategory { CategoryName = "(Genel)" };
                ProcessAttributes(pool, "", generalCat.Settings);
                model.Categories.Add(generalCat);

                // 2. Alt Kategoriler (CPU, İşlem Modeli, Geri Dönüştürme vb.)
                foreach (ConfigurationElement subElement in pool.ChildElements)
                {
                    string tagName = subElement.ElementTagName;
                    string catTitle = AppPoolMetadata.CategoryNames.TryGetValue(tagName, out var catName)
                        ? catName
                        : tagName;

                    var category = new PoolSettingCategory { CategoryName = catTitle };
                    ProcessAttributes(subElement, tagName, category.Settings);

                    // Alt elemanlar (örn: recycling.periodicRestart)
                    foreach (ConfigurationElement innerChild in subElement.ChildElements)
                    {
                        ProcessAttributes(innerChild, $"{tagName}.{innerChild.ElementTagName}", category.Settings, 1);
                    }

                    if (category.Settings.Count > 0)
                    {
                        model.Categories.Add(category);
                    }
                }
            }
            catch
            {
                // Hata durumunda boş model döner
            }

            return model;
        }

        //region apppoolmetadatasız
        //public PoolAdvancedSettingsViewModel GetPoolAdvancedSettings(string poolName)
        //{
        //    var model = new PoolAdvancedSettingsViewModel { PoolName = poolName };

        //    try
        //    {
        //        using var sm = new ServerManager();
        //        var pool = sm.ApplicationPools[poolName];
        //        if (pool == null) return model;

        //        void ProcessAttributes(ConfigurationElement element, List<PoolSettingItem> targetList, int indentLevel = 0)
        //        {
        //            foreach (ConfigurationAttribute attr in element.Attributes)
        //            {
        //                // Şifre alanını güvenlik için atla
        //                if (attr.Name.Equals("password", StringComparison.OrdinalIgnoreCase))
        //                    continue;

        //                targetList.Add(new PoolSettingItem
        //                {
        //                    Name = attr.Name,
        //                    Value = attr.Value?.ToString() ?? "-",
        //                    IndentLevel = indentLevel
        //                });
        //            }
        //        }

        //        // 1. Genel (Root) Özellikler
        //        var generalCat = new PoolSettingCategory { CategoryName = "(General)" };
        //        ProcessAttributes(pool, generalCat.Settings);
        //        model.Categories.Add(generalCat);

        //        // 2. Alt Kategoriler (processModel, recycling, cpu, failure...)
        //        foreach (ConfigurationElement subElement in pool.ChildElements)
        //        {
        //            var category = new PoolSettingCategory { CategoryName = subElement.ElementTagName };
        //            ProcessAttributes(subElement, category.Settings);

        //            // Varsa alt-alt elemanlar (örn: recycling.periodicRestart)
        //            foreach (ConfigurationElement innerChild in subElement.ChildElements)
        //            {
        //                ProcessAttributes(innerChild, category.Settings, 1);
        //            }

        //            if (category.Settings.Count > 0)
        //            {
        //                model.Categories.Add(category);
        //            }
        //        }
        //    }
        //    catch
        //    {
        //        // Hata durumunda boş model döner
        //    }

        //    return model;
        //}
        //endregion
    }
}