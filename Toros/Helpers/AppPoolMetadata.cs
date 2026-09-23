using System;
using System.Collections.Generic;

namespace Toros.Helpers
{
    public static class AppPoolMetadata
    {
        public static readonly Dictionary<string, string> DisplayNames = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            // (Genel)
            { "managedRuntimeVersion", ".NET CLR Sürümü" },
            { "enable32BitAppOnWin64", "32-Bit Uygulamaları Etkinleştir" },
            { "name", "Adı" },
            { "startMode", "Başlangıç Modu" },
            { "queueLength", "Sıra Uzunluğu" },
            { "managedPipelineMode", "Yönetilen Ardışık Düzen Modu" },
            { "autoStart", "Otomatik Başlat" },

            // CPU
            { "cpu.smpProcessorAffinityMask", "İşlemci Benzeşim Maskesi" },
            { "cpu.smpProcessorAffinityMask64", "İşlemci Benzeşim Maskesi (64-bit)" },
            { "cpu.smpAffinitized", "İşlemci Benzeşimi Etkin" },
            { "cpu.limit", "Sınır (yüzde)" },
            { "cpu.resetInterval", "Sınır Aralığı (dakika)" },
            { "cpu.action", "Sınırlama Eylemi" },

            // Geri Dönüştürme
            { "recycling.periodicRestart.time", "Düzenli Zaman Aralığı (dakika)" },
            { "recycling.periodicRestart.requests", "İstek Sınırı" },
            { "recycling.disallowOverlappingRotation", "Örtüşen Geri Dönüşümü Devre Dışı Bırak" },
            { "recycling.periodicRestart.privateMemory", "Özel Bellek Sınırı (KB)" },
            { "recycling.periodicRestart.memory", "Sanal Bellek Sınırı (KB)" },
            { "recycling.disallowRotationOnConfigChange", "Yapılandırma Değişikliklerinde Geri Dönüştür" },

            // Hızlı Çökme Koruması
            { "failure.loadBalancerCapabilities", "\"Hizmet Kullanılamıyor\" Yanıt Türü" },
            { "failure.rapidFailProtectionMaxCrashes", "En Fazla Hata Sayısı" },
            { "failure.rapidFailProtection", "Etkin" },
            { "failure.rapidFailProtectionInterval", "Hata Aralığı (dakika)" },
            { "failure.autoShutdownExe", "Kapatma Çalıştırılabiliri" },
            { "failure.autoShutdownParams", "Kapatma Çalıştırılabiliri Parametreleri" },

            // İşlem Modeli
            { "processModel.startupTimeLimit", "Başlama Süresi Sınırı (saniye)" },
            { "processModel.idleTimeoutAction", "Boşta Kalma Zaman Aşımı Eylemi" },
            { "processModel.idleTimeout", "Boşta Zaman Aşımı (dakika)" },
            { "processModel.maxProcesses", "En Fazla Çalışan İşlem Sayısı" },
            { "processModel.pingResponseTime", "En Uzun Ping Yanıt Süresi (saniye)" },
            { "processModel.shutdownTimeLimit", "Kapanma Süresi Sınırı (saniye)" },
            { "processModel.identityType", "Kimlik" },
            { "processModel.loadUserProfile", "Kullanıcı Profilini Yükle" },
            { "processModel.pingInterval", "Ping Dönemi (saniye)" },
            { "processModel.pingingEnabled", "Ping Etkin" },

            // İşlem Tek Bırakma
            { "failure.orphanActionExe", "Çalıştırılabilir" },
            { "failure.orphanActionParams", "Çalıştırılabilir Parametreleri" },
            { "failure.orphanWorkerProcess", "Etkin" }
        };

        public static readonly Dictionary<string, string> CategoryNames = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            { "general", "(Genel)" },
            { "cpu", "CPU" },
            { "recycling", "Geri Dönüştürme" },
            { "failure", "Hızlı Çökme Koruması" },
            { "processmodel", "İşlem Modeli" }
        };

        public static object FormatValue(string fullKey, object? rawVal)
        {
            if (rawVal == null) return "-";

            if (fullKey.IndexOf("startupTimeLimit", StringComparison.OrdinalIgnoreCase) >= 0 ||
                fullKey.IndexOf("shutdownTimeLimit", StringComparison.OrdinalIgnoreCase) >= 0 ||
                fullKey.IndexOf("pingResponseTime", StringComparison.OrdinalIgnoreCase) >= 0 ||
                fullKey.IndexOf("pingInterval", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                if (rawVal is TimeSpan tsSec) return (long)tsSec.TotalSeconds;
            }

            if (rawVal is TimeSpan tsMin)
            {
                return (long)tsMin.TotalMinutes;
            }

            string valStr = rawVal.ToString() ?? "";

            switch (fullKey.ToLowerInvariant())
            {
                case "managedpipelinemode":
                    return valStr == "0" ? "Integrated" : (valStr == "1" ? "Classic" : valStr);

                case "startmode":
                    return valStr == "0" ? "OnDemand" : (valStr == "1" ? "AlwaysRunning" : valStr);

                case "processmodel.idletimeoutaction":
                    return valStr == "0" ? "Terminate" : (valStr == "1" ? "Suspend" : valStr);

                case "processmodel.identitytype":
                    switch (valStr)
                    {
                        case "0": return "LocalSystem";
                        case "1": return "LocalService";
                        case "2": return "NetworkService";
                        case "3": return "SpecificUser";
                        case "4": return "ApplicationPoolIdentity";
                        default: return valStr;
                    }

                case "failure.loadbalancercapabilities":
                    return valStr == "2" ? "HttpLevel" : (valStr == "1" ? "TcpLevel" : valStr);

                case "managedruntimeversion":
                    return string.IsNullOrEmpty(valStr) ? "Yönetilen Kod Yok" : valStr;

                case "recycling.disallowrotationonconfigchange":
                    return valStr.Equals("True", StringComparison.OrdinalIgnoreCase) ? "False" : "True";
            }

            return rawVal;
        }
    }
}