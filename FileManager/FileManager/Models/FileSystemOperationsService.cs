using Microsoft.VisualBasic.FileIO;
using Serilog;
using System;
using System.IO;
using System.IO.Compression;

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

    public class FilePropertiesInfo
    {
        public string Name { get; set; }
        public string FullPath { get; set; }
        public long SizeBytes { get; set; }
        public DateTime CreationTime { get; set; }
        public DateTime LastWriteTime { get; set; }
        public FileAttributes Attributes { get; set; }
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

        public FilePropertiesInfo GetFileProperties(string filePath)
        {
            var fileInfo = new FileInfo(filePath);
            if (!fileInfo.Exists)
                throw new FileNotFoundException($"Файл не найден: {filePath}");

            return new FilePropertiesInfo
            {
                Name = fileInfo.Name,
                FullPath = fileInfo.FullName,
                SizeBytes = fileInfo.Length,
                CreationTime = fileInfo.CreationTime,
                LastWriteTime = fileInfo.LastWriteTime,
                Attributes = fileInfo.Attributes
            };
        }

        public string ArchiveItem(string sourcePath, string fallbackDirectory)
        {
            bool isDirectory = Directory.Exists(sourcePath);
            bool isFile = File.Exists(sourcePath);

            if (!isDirectory && !isFile)
                throw new FileNotFoundException($"Элемент не найден: {sourcePath}");

            string parentDir = Path.GetDirectoryName(sourcePath) ?? fallbackDirectory;
            string itemName = Path.GetFileName(sourcePath);
            string baseName = isDirectory
                ? itemName
                : Path.GetFileNameWithoutExtension(itemName);

            string zipPath = Path.Combine(parentDir, $"{baseName}.zip");
            int counter = 1;
            while (File.Exists(zipPath))
            {
                zipPath = Path.Combine(parentDir, $"{baseName} ({counter++}).zip");
            }

            if (isDirectory)
            {
                ZipFile.CreateFromDirectory(sourcePath, zipPath);
            }
            else
            {
                string tempFolder = Path.Combine(Path.GetTempPath(), "FileManagerZip_" + Guid.NewGuid().ToString("N"));
                Directory.CreateDirectory(tempFolder);
                try
                {
                    File.Copy(sourcePath, Path.Combine(tempFolder, itemName));
                    ZipFile.CreateFromDirectory(tempFolder, zipPath);
                }
                finally
                {
                    if (Directory.Exists(tempFolder))
                        Directory.Delete(tempFolder, true);
                }
            }

            _log.Information("Создан архив {ZipPath} из {SourcePath}", zipPath, sourcePath);
            return zipPath;
        }

        public string CopyToSpecialFolder(string sourcePath, Environment.SpecialFolder folder)
        {
            string targetDir = Environment.GetFolderPath(folder);
            string name = Path.GetFileName(sourcePath);
            string destPath = Path.Combine(targetDir, name);

            if (Directory.Exists(sourcePath))
            {
                CopyDirectoryRecursive(sourcePath, destPath);
            }
            else if (File.Exists(sourcePath))
            {
                File.Copy(sourcePath, destPath, overwrite: false);
            }
            else
            {
                throw new FileNotFoundException($"Элемент не найден: {sourcePath}");
            }

            _log.Information("Элемент {SourcePath} отправлен в {DestPath}", sourcePath, destPath);
            return targetDir;
        }

        public string CreateShortcut(string targetPath, string fallbackDirectory)
        {
            if (!File.Exists(targetPath) && !Directory.Exists(targetPath))
                throw new FileNotFoundException($"Элемент не найден: {targetPath}");

            string parentDir = Path.GetDirectoryName(targetPath) ?? fallbackDirectory;
            string itemName = Path.GetFileName(targetPath);
            string baseName = Directory.Exists(targetPath)
                ? itemName
                : Path.GetFileNameWithoutExtension(itemName);

            string shortcutPath = Path.Combine(parentDir, $"{baseName} - ярлык.url");
            string uriString = new Uri(targetPath).AbsoluteUri;
            File.WriteAllText(shortcutPath, $"[InternetShortcut]{Environment.NewLine}URL={uriString}{Environment.NewLine}");

            _log.Information("Создан ярлык {ShortcutPath} для {TargetPath}", shortcutPath, targetPath);
            return shortcutPath;
        }

        public void MoveToRecycleBin(string path)
        {
            if (Directory.Exists(path))
            {
                Microsoft.VisualBasic.FileIO.FileSystem.DeleteDirectory(
                    path,
                    UIOption.AllDialogs,
                    RecycleOption.SendToRecycleBin,
                    UICancelOption.ThrowException);
                _log.Information("Папка перемещена в корзину: {Path}", path);
            }
            else if (File.Exists(path))
            {
                Microsoft.VisualBasic.FileIO.FileSystem.DeleteFile(
                    path,
                    UIOption.AllDialogs,
                    RecycleOption.SendToRecycleBin,
                    UICancelOption.ThrowException);
                _log.Information("Файл перемещён в корзину: {Path}", path);
            }
        }

        public void PasteItem(string sourcePath, string targetDirectory, bool isCut)
        {
            if (string.IsNullOrWhiteSpace(sourcePath) || (!File.Exists(sourcePath) && !Directory.Exists(sourcePath)))
                throw new FileNotFoundException("Исходный элемент не найден.");

            string name = Path.GetFileName(sourcePath);
            if (string.IsNullOrEmpty(name))
                throw new InvalidOperationException("Не удалось определить имя элемента.");

            string destPath = Path.Combine(targetDirectory, name);

            string fullSource = Path.GetFullPath(sourcePath).TrimEnd('\\');
            string fullDest = Path.GetFullPath(destPath).TrimEnd('\\');

            if (string.Equals(fullSource, fullDest, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("Элемент уже находится в этой папке.");

            if (isCut && Directory.Exists(sourcePath))
            {
                string normalizedSource = fullSource + "\\";
                string normalizedDest = fullDest + "\\";
                if (normalizedDest.StartsWith(normalizedSource, StringComparison.OrdinalIgnoreCase))
                    throw new InvalidOperationException("Нельзя переместить папку саму в себя.");
            }

            if (File.Exists(destPath) || Directory.Exists(destPath))
                throw new IOException($"Элемент «{name}» уже существует в папке назначения.");

            if (Directory.Exists(sourcePath))
            {
                if (isCut)
                {
                    CopyDirectoryRecursive(sourcePath, destPath);
                    Directory.Delete(sourcePath, recursive: true);
                }
                else
                {
                    CopyDirectoryRecursive(sourcePath, destPath);
                }
            }
            else
            {
                if (isCut)
                {
                    File.Move(sourcePath, destPath);
                }
                else
                {
                    File.Copy(sourcePath, destPath, overwrite: false);
                }
            }

            _log.Information("Операция вставки ({IsCut}): {SourcePath} -> {DestPath}", isCut ? "Move" : "Copy", sourcePath, destPath);
        }

        public static void CopyDirectoryRecursive(string sourceDir, string destinationDir)
        {
            Directory.CreateDirectory(destinationDir);

            foreach (string file in Directory.GetFiles(sourceDir))
            {
                string destFile = Path.Combine(destinationDir, Path.GetFileName(file));
                File.Copy(file, destFile, overwrite: false);
            }

            foreach (string dir in Directory.GetDirectories(sourceDir))
            {
                string destSubDir = Path.Combine(destinationDir, Path.GetFileName(dir));
                CopyDirectoryRecursive(dir, destSubDir);
            }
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

        public void OpenWithDialog(string filePath)
        {
            ShellOpenWithHelper.ShowOpenWithDialog(filePath);
            _log.Information("Открыт диалог 'Открыть с помощью' для {Path}", filePath);
        }
    }
}