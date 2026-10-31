using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;


namespace FileManager.Models
{
    public class SettingsConfig
    {
        [Required(ErrorMessage = "Путь не должен быть пустым")]
        public string LeftFilePath { get; set; } = @"C:\";
        [Required(ErrorMessage = "Путь не должен быть пустым")]
        public string RightFilePath { get; set; } = @"C:\";

        public bool IsDualPanelMode { get; set; } = true;

        [Display(Name = "Красный компонент цвета")]
        [Description("Интенсивность красного цвета от 0 до 255")]
        public byte BgRed { get; set; } = 255;
        [Display(Name = "Зелёный компонент цвета")]
        [Description("Интенсивность зеленого цвета от 0 до 255")]
        public byte BgGreen { get; set; } = 255;
        [Display(Name = "Синий компонент цвета")]
        [Description("Интенсивность синего цвета от 0 до 255")]
        public byte BgBlue { get; set; } = 255;
    }
}