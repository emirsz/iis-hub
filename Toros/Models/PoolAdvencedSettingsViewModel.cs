using System.Collections.Generic;

namespace Toros.Models
{
    public class PoolSettingItem
    {
        public string Name { get; set; } = string.Empty;
        public string Value { get; set; } = string.Empty;
        public int IndentLevel { get; set; } = 0;
    }

    public class PoolSettingCategory
    {
        public string CategoryName { get; set; } = string.Empty;
        public List<PoolSettingItem> Settings { get; set; } = new();
    }

    public class PoolAdvancedSettingsViewModel
    {
        public string PoolName { get; set; } = string.Empty;
        public List<PoolSettingCategory> Categories { get; set; } = new();
    }
}