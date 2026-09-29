using Microsoft.Web.Administration;
using System.Xml.Linq;
using Toros.Helpers;
using Toros.Models;
using log4net;

namespace Toros.Services
{
    public class IisService : IIisService
    {
        private static readonly ILog _log = LogManager.GetLogger(typeof(IisService));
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
                        string appSettings = Path.Combine(physicalPath, "appsettings.json");
                        string binFolder = Path.Combine(physicalPath, "bin");

                        //Uygulamanın logs klasörünün fiziki varlığını kontrol et
                        string logsFolder = Path.Combine(physicalPath, "logs");
                        bool hasLogs = Directory.Exists(logsFolder) || Directory.Exists(Path.Combine(physicalPath, "Logs"));

                        list.Add(new IisAppViewModel
                        {
                            SiteName = site.Name,
                            AppPath = app.Path,
                            AppPoolName = app.ApplicationPoolName,
                            PoolState = poolState,
                            PipelineMode = pipelineMode,
                            PhysicalPath = physicalPath,
                            HasLogsFolder = hasLogs,
                            HasWebConfig = File.Exists(webConfig),
                            WebConfigPath = webConfig,
                            HasLog4NetConfig = File.Exists(logConfig),
                            Log4NetConfigPath = logConfig,
                            HasAppSettings = File.Exists(appSettings),
                            AppSettingsPath = appSettings,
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

                    _log.InfoFormat("State: Recycle User: {0} Pool Name: {1}", Environment.UserName, poolName);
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

                    string actionState = "";

                    // Havuz durmuşsa veya durduruluyorsa başlatacağız -> Started
                    // Havuz çalışıyorsa durduracağız -> Stopped

                    if (pool.State == ObjectState.Started || pool.State == ObjectState.Starting)
                    {
                        pool.Stop();
                        actionState = "Stopped";
                    }
                    else
                    {
                        pool.Start();
                        actionState = "Started";
                    }

                    _log.InfoFormat("State: {0} User: {1} Pool Name: {2}", actionState, Environment.UserName, poolName);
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
        public AppFeaturesViewModel GetAppFeatures(string siteName, string appPath)
        {
            var model = new AppFeaturesViewModel
            {
                SiteName = siteName,
                AppPath = appPath
            };


            #region Http Response Headers
            
            try
            {
                using (var sm = new Microsoft.Web.Administration.ServerManager())
                {
                    // Path formatını hazırlama (Örn: "/AppPool" veya "/")
                    string normalizedPath = string.IsNullOrWhiteSpace(appPath) ? "/" : appPath.Trim();
                    if (!normalizedPath.StartsWith("/")) normalizedPath = "/" + normalizedPath;
                    if (normalizedPath.Length > 1 && normalizedPath.EndsWith("/")) normalizedPath = normalizedPath.TrimEnd('/');

                    // 1. Web konfigürasyonunu alıyoruz
                    var config = sm.GetWebConfiguration(siteName, normalizedPath);

                    // 2. Doğru ana bölüm: system.webServer/httpProtocol
                    var httpProtocolSection = config.GetSection("system.webServer/httpProtocol");

                    if (httpProtocolSection != null)
                    {
                        // 3. customHeaders bu bölümün altındaki bir ögedir
                        var customHeadersElement = httpProtocolSection.GetChildElement("customHeaders");
                        if (customHeadersElement != null)
                        {
                            var collection = customHeadersElement.GetCollection();
                            foreach (Microsoft.Web.Administration.ConfigurationElement header in collection)
                            {
                                var name = header.GetAttributeValue("name")?.ToString() ?? "";
                                var value = header.GetAttributeValue("value")?.ToString() ?? "";
                                var entryType = header.IsLocallyStored ? "Yerel" : "Devralınmış";

                                if (!string.IsNullOrEmpty(name))
                                {
                                    model.Headers.Add(new HeaderItem
                                    {
                                        Name = name,
                                        Value = value,
                                        EntryType = entryType
                                    });
                                }
                            }
                        }
                    }
#endregion

            #region Authentication
                    // ==========================================
                    // 2. KİMLİK DOĞRULAMA (AUTHENTICATION)
                    // ==========================================
                    var authDefinitions = new[]
            {
                new {
                    Name = "Anonim Kimlik Doğrulaması",
                    Section = "system.webServer/security/authentication/anonymousAuthentication",
                    Attribute = "enabled",
                    ResponseType = "-",
                    IsSpecialMode = false
                },
                new {
                    Name = "ASP.NET Kimliğe Bürünme",
                    Section = "system.web/identity",
                    Attribute = "impersonate",
                    ResponseType = "-",
                    IsSpecialMode = false
                },
                new {
                    Name = "Forms Kimlik Doğrulaması",
                    Section = "system.web/authentication",
                    Attribute = "mode",
                    ResponseType = "HTTP 302 Oturum Açma/Yönlendirme",
                    IsSpecialMode = true
                },
                new {
                    Name = "Windows Kimlik Doğrulaması",
                    Section = "system.webServer/security/authentication/windowsAuthentication",
                    Attribute = "enabled",
                    ResponseType = "HTTP 401 Sınaması",
                    IsSpecialMode = false
                }
            };

            foreach (var authDef in authDefinitions)
            {
                try
                {
                    var section = config.GetSection(authDef.Section);
                    if (section == null)
                    {
                        model.Auths.Add(new AuthItem
                        {
                            Name = authDef.Name,
                            isEnabled = false,
                            ResponseType = "Bölüm Bulunamadı"
                        });
                        continue;
                    }

                    bool enabled;
                    if (authDef.IsSpecialMode)
                    {
                        var modeValue = section.GetAttributeValue(authDef.Attribute)?.ToString() ?? string.Empty;
                        enabled = modeValue.Equals("Forms", StringComparison.OrdinalIgnoreCase);
                    }
                    else
                    {
                        var rawValue = section.GetAttributeValue(authDef.Attribute);
                        enabled = rawValue is bool b && b;
                    }

                    model.Auths.Add(new AuthItem
                    {
                        Name = authDef.Name,
                        isEnabled = enabled,
                        ResponseType = authDef.ResponseType
                    });
                }
                catch
                {
                    // IIS üzerinde o rol/özellik (örn. Windows Auth modülü) kurulu değilse
                    model.Auths.Add(new AuthItem
                    {
                        Name = authDef.Name,
                        isEnabled = false,
                        ResponseType = "Yüklü Değil / Erişilemedi"
                    });
                }
            }
                    #endregion

                }
            }

            #region catch exceptions
            catch (Exception ex)
    {
        // Tüm config dosyası açılamazsa (örn. disk bozuk, yetki yok, web.config XML sözdizimi bozuk)
        model.Headers.Add(new HeaderItem
        {
        Name = "Yapılandırma Hatası",
            Value = ex.Message,
            EntryType = "Kritik"
        });
            }       
            #endregion

return model;
}
        
        #region without apppoolmetadata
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
        #endregion
    }
}