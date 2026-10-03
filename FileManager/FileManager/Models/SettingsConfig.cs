using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;

namespace FileManager.Models
{
    public class SettingsConfig
    {
        public string LeftFilePath { get; set; } = @"C:\";
        public string RightFilePath { get; set; } = @"C:\";

        public bool IsDualPanelMode { get; set; } = true;

        public string BackGroundColorHex { get; set; } = "#FFFFFF";
    }
}
