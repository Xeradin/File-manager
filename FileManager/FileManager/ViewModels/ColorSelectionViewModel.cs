using System;
using System.Windows.Media;

namespace FileManager.ViewModels
{
    public class ColorSelectionViewModel : ViewModelBase
    {
        private byte _red = 255;
        private byte _green = 255;
        private byte _blue = 255;
        private string _hexColor = "#FFFFFF";
        private bool _isUpdatingHex = false; // Защита от рекурсии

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

        public string HexColor
        {
            get => _hexColor;
            set
            {
                if (_hexColor == value || _isUpdatingHex) return;

                _hexColor = value;
                OnPropertyChanged();

                // Пытаемся распарсить HEX
                if (TryParseHex(value, out byte r, out byte g, out byte b))
                {
                    _isUpdatingHex = true; // Блокируем обратное обновление
                    Red = r;
                    Green = g;
                    Blue = b;
                    _isUpdatingHex = false;
                }
            }
        }

        public SolidColorBrush BackColor => new SolidColorBrush(Color.FromRgb(Red, Green, Blue));

        private void UpdateColor()
        {
            OnPropertyChanged(nameof(BackColor));

            if (!_isUpdatingHex)
            {
                // Обновляем текст в поле HEX
                _hexColor = $"#{Red:X2}{Green:X2}{Blue:X2}";
                OnPropertyChanged(nameof(HexColor));
            }
        }

        private bool TryParseHex(string hex, out byte r, out byte g, out byte b)
        {
            r = g = b = 0;
            if (string.IsNullOrWhiteSpace(hex)) return false;

            hex = hex.TrimStart('#');
            if (hex.Length != 6) return false;

            return byte.TryParse(hex.Substring(0, 2), System.Globalization.NumberStyles.HexNumber, null, out r) &&
                   byte.TryParse(hex.Substring(2, 2), System.Globalization.NumberStyles.HexNumber, null, out g) &&
                   byte.TryParse(hex.Substring(4, 2), System.Globalization.NumberStyles.HexNumber, null, out b);
        }
    }
}