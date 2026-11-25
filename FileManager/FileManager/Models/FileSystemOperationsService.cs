using Serilog;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileManager.Models
{
    public class DirectoryPropertiesInfo
    {
        public string FullPath { get; set; }
        public DateTime CreationTime { get; set; }
        public DateTime LastWriteTime { get; set; }
        public int FolderCount { get; set; }
        public int FileCount { get; set; }
        public long TotalFilesSizeBytes { get; set; }
    }

    public class FileSystemOperationsService
    {
        private static readonly ILogger _log = Log.ForContext<FileSystemOperationsService>();

        public string CreateFolder(string parentDirectory, string baseName = "Новая папка")
        {
            string targetPath = GetUniquePath(parentDirectory, baseName, isFile: false);
            Directory.CreateDirectory(targetPath);
            _log.Information("Создана папка {Path}", targetPath);
            return targetPath;
        }

        public string CreateTextFile(string parentDirectory, string baseName = "Новый текстовый документ", string extension = ".txt")
        {
            string targetPath = GetUniquePath(parentDirectory, baseName, isFile: true, extension: extension);
            using (File.Create(targetPath)) { }
            _log.Information("Создан файл {Path}", targetPath);
            return targetPath;
        }

        public DirectoryPropertiesInfo GetDirectoryProperties(string directoryPath)
        {
            var dirInfo = new DirectoryInfo(directoryPath);
            if (!dirInfo.Exists)
                throw new DirectoryNotFoundException($"Директория не найдена: {directoryPath}");

            int folderCount = 0;
            int fileCount = 0;
            long totalSize = 0;

            try
            {
                foreach (var d in dirInfo.GetDirectories())
                    folderCount++;

                foreach (var f in dirInfo.GetFiles())
                {
                    fileCount++;
                    totalSize += f.Length;
                }
            }
            catch (UnauthorizedAccessException ex)
            {
                _log.Warning(ex, "Неполный доступ при чтении свойств папки {Path}", directoryPath);
            }

            return new DirectoryPropertiesInfo
            {
                FullPath = dirInfo.FullName,
                CreationTime = dirInfo.CreationTime,
                LastWriteTime = dirInfo.LastWriteTime,
                FolderCount = folderCount,
                FileCount = fileCount,
                TotalFilesSizeBytes = totalSize
            };
        }

        private static string GetUniquePath(string directory, string baseName, bool isFile, string extension = "")
        {
            string candidateName = isFile ? $"{baseName}{extension}" : baseName;
            string candidatePath = Path.Combine(directory, candidateName);

            int index = 2;
            while (File.Exists(candidatePath) || Directory.Exists(candidatePath))
            {
                candidateName = isFile
                    ? $"{baseName} ({index}){extension}"
                    : $"{baseName} ({index})";
                candidatePath = Path.Combine(directory, candidateName);
                index++;
            }

            return candidatePath;
        }
    }
}
