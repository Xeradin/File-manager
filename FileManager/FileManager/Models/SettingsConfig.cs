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
        public string FilePath1 { get; set; } = @"C:\";
        public string FilePath2 { get; set; } = @"C:\";

        public bool IsDualPanelMode { get; set; } = true;

        public string BackGroundColor { get; set; } = "#FFFFFF";
    }
}
