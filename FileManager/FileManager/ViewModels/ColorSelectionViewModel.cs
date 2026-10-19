using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;

namespace FileManager.ViewModels
{
    public class ColorSelectionViewModel : ViewModelBase
    {
        private byte _red = 255;
        private byte _green = 255;
        private byte _blue = 255;

        public byte Red
        {
            get => _red;
            set
            {
                if (_red != value)
                {
                    _red = value;
                    OnPropertyChanged();
                    UpdateColor();
                }
            }
        }

        public byte Blue
        {
            get => _blue;
            set
            {
                if (_blue != value)
                {
                    _blue = value;
                    OnPropertyChanged();
                    UpdateColor();
                }
            }
        }
        
        public byte Green
        {
            get => _green;
            set
            {
                if (_green != value)
                {
                    _green = value;
                    OnPropertyChanged();
                    UpdateColor();
                }
            }
        }

        // Цвет в HEX-формате для сохранения в SettingsConfig
        public string SelectedColorHex => $"#{Red:X2}{Green:X2}{Blue:X2}";

        public SolidColorBrush BackColor => new SolidColorBrush(Color.FromRgb(Red, Green, Blue));

        private void UpdateColor()
        {
            OnPropertyChanged(nameof(SelectedColorHex));
            OnPropertyChanged(nameof(BackColor));
        }

    }
}
