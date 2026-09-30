using System;
using System.Collections.Generic;

namespace Toros.Helpers
{
    public static class AppPoolMetadata
    {
        public static readonly Dictionary<string, string> DisplayNames = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            // (General)
            { "managedRuntimeVersion", ".NET CLR Version" },
            { "enable32BitAppOnWin64", "Enable 32-Bit Applications" },
            { "name", "Name" },
            { "startMode", "Start Mode" },
            { "queueLength", "Queue Length" },
            { "managedPipelineMode", "Managed Pipeline Mode" },
            { "autoStart", "Start Automatically" },
            { "enableEmulationOnWinArm64", "Enable Emulation on ARM64" },
            { "managedRuntimeLoader", "Managed Runtime Loader" },
            { "enableConfigurationOverride", "Enable Configuration Override" },
            { "clrConfigFile", "CLR Config File" },
            { "passAnonymousToken", "Pass Anonymous Token" },
            { "state", "State" },
            { "applicationPoolSid", "Application Pool SID" },

            // CPU
            { "cpu.smpProcessorAffinityMask", "Processor Affinity Mask" },
            { "cpu.smpProcessorAffinityMask64", "Processor Affinity Mask (64-bit)" },
            { "cpu.smpAffinitized", "Processor Affinity Enabled" },
            { "cpu.limit", "Limit (percent)" },
            { "cpu.resetInterval", "Limit Interval (minutes)" },
            { "cpu.action", "Limit Action" },
            { "cpu.smpProcessorAffinityMask2", "Processor Affinity Mask (64-bit)" }, // bazı sürümlerde bu isimle geçer
            { "cpu.processorGroup", "Processor Group" },
            { "cpu.numaNodeAssignment", "NUMA Node Assignment" },
            { "cpu.numaNodeAffinityMode", "NUMA Node Affinity Mode" },

            // Recycling
            { "recycling.periodicRestart.time", "Regular Time Interval (minutes)" },
            { "recycling.periodicRestart.requests", "Request Limit" },
            { "recycling.disallowOverlappingRotation", "Disable Overlapped Recycle" },
            { "recycling.periodicRestart.privateMemory", "Private Memory Limit (KB)" },
            { "recycling.periodicRestart.memory", "Virtual Memory Limit (KB)" },
            { "recycling.disallowRotationOnConfigChange", "Disable Recycling for Configuration Changes" },
            { "recycling.logEventOnRecycle", "Generate Recycle Event Log Entry" },

            // Rapid-Fail Protection
            { "failure.loadBalancerCapabilities", "\"Service Unavailable\" Response Type" },
            { "failure.rapidFailProtectionMaxCrashes", "Maximum Failures" },
            { "failure.rapidFailProtection", "Enabled" },
            { "failure.rapidFailProtectionInterval", "Failure Interval (minutes)" },
            { "failure.autoShutdownExe", "Shutdown Executable" },
            { "failure.autoShutdownParams", "Shutdown Executable Parameters" },

            // Process Model
            { "processModel.startupTimeLimit", "Startup Time Limit (seconds)" },
            { "processModel.idleTimeoutAction", "Idle Time-out Action" },
            { "processModel.idleTimeout", "Idle Time-out (minutes)" },
            { "processModel.maxProcesses", "Maximum Worker Processes" },
            { "processModel.pingResponseTime", "Ping Maximum Response Time (seconds)" },
            { "processModel.shutdownTimeLimit", "Shutdown Time Limit (seconds)" },
            { "processModel.identityType", "Identity" },
            { "processModel.loadUserProfile", "Load User Profile" },
            { "processModel.pingInterval", "Ping Period (seconds)" },
            { "processModel.pingingEnabled", "Ping Enabled" },
            { "processModel.userName", "User Name" },
            { "processModel.requestQueueDelegatorIdentity", "Request Queue Delegator Identity" },
            { "processModel.setProfileEnvironment", "Set Profile Environment" },
            { "processModel.logonType", "Logon Type" },
            { "processModel.manualGroupMembership", "Manual Group Membership" },
            { "processModel.logEventOnProcessModel", "Generate Process Model Event Log Entry" },

            // Process Orphaning
            { "failure.orphanActionExe", "Executable" },
            { "failure.orphanActionParams", "Executable Parameters" },
            { "failure.orphanWorkerProcess", "Enabled" }
        };

        public static readonly Dictionary<string, string> CategoryNames = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            { "general", "(General)" },
            { "cpu", "CPU" },
            { "recycling", "Recycling" },
            { "failure", "Rapid-Fail Protection" },
            { "processmodel", "Process Model" },
            { "orphan", "Process Orphaning" }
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
                    return string.IsNullOrEmpty(valStr) ? "No Managed Code" : valStr;

                case "recycling.disallowrotationonconfigchange":
                    return valStr.Equals("True", StringComparison.OrdinalIgnoreCase) ? "False" : "True";

                case "cpu.action":
                    switch (valStr)
                    {
                        case "0": return "NoAction";
                        case "1": return "KillW3wp";
                        case "2": return "Throttle";
                        case "3": return "ThrottleUnderLoad";
                        default: return valStr;
                    }

                case "processmodel.logontype":
                    switch (valStr)
                    {
                        case "0": return "LogonBatch";
                        case "1": return "LogonInteractive";
                        default: return valStr;
                    }

                case "state":
                    switch (valStr)
                    {
                        case "1": return "Started";
                        case "2": return "Starting";
                        case "3": return "Stopped";
                        case "4": return "Stopping";
                        default: return valStr;
                    }
            }

            return rawVal;
        }
    }
}