using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MVVM.Core;

namespace FileManager.ViewModels
{
    public class FileItemViewModel : ViewModelBase
    {
        public string Name { get; set; }
        public string FullPath { get; set; }
        public bool IsDirectory { get; set; }
        public string FileExtension { get; set; }
        public long SizeBytes { get; set; }
        public string SizeDisplay { get; set; }
        public DateTime LastModified { get; set; }

        private bool _isDifferentFromOtherPane;
        public bool IsDifferentFromOtherPane
        {
            get => _isDifferentFromOtherPane;
            set
            {
                if (_isDifferentFromOtherPane != value)
                {
                    _isDifferentFromOtherPane = value;
                    OnPropertyChanged();
                }
            }
        }
    }
}
