using MVVM.Core;
using System.IO;

namespace FileManager.Models
{
    public class ClipboardService : ViewModelBase
    {
        private string _sourcePath;
        private bool _isCut;

        public string SourcePath
        {
            get => _sourcePath;
            private set
            {
                if (_sourcePath != value)
                {
                    _sourcePath = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(CanPaste));
                }
            }
        }

        public bool IsCut
        {
            get => _isCut;
            private set
            {
                if (_isCut != value)
                {
                    _isCut = value;
                    OnPropertyChanged();
                }
            }
        }

        public bool CanPaste =>
            !string.IsNullOrWhiteSpace(SourcePath) &&
            (File.Exists(SourcePath) || Directory.Exists(SourcePath));

        public void SetCopy(string sourcePath)
        {
            SourcePath = sourcePath;
            IsCut = false;
        }

        public void SetCut(string sourcePath)
        {
            SourcePath = sourcePath;
            IsCut = true;
        }

        public void Clear()
        {
            SourcePath = null;
            IsCut = false;
        }
    }
}
