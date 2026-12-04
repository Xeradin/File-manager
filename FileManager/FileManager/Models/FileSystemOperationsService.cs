using Microsoft.VisualBasic.FileIO;
using Serilog;
using System;
using System.IO;
using System.IO.Compression;

namespace FileManager.Models
{
    /// <summary>
    /// Содержит сводную информацию о каталоге и вложенных в него элементах.
    /// </summary>
    public class DirectoryPropertiesInfo
    {
        /// <summary>
        /// Возвращает или задаёт полный путь к каталогу.
        /// </summary>
        public string FullPath { get; set; }
        /// <summary>
        /// Возвращает или задаёт дату и время создания каталога.
        /// </summary>
        public DateTime CreationTime { get; set; }
        /// <summary>
        /// Возвращает или задаёт дату и время последнего изменения каталога.
        /// </summary>
        public DateTime LastWriteTime { get; set; }
        /// <summary>
        /// Возвращает или задаёт количество подкаталогов верхнего уровня.
        /// </summary>
        public int FolderCount { get; set; }
        /// <summary>
        /// Возвращает или задаёт количество файлов верхнего уровня.
        /// </summary>
        public int FileCount { get; set; }
        /// <summary>
        /// Возвращает или задаёт суммарный размер файлов верхнего уровня в байтах.
        /// </summary>
        public long TotalFilesSizeBytes { get; set; }
    }

    /// <summary>
    /// Содержит метаданные и атрибуты конкретного файла.
    /// </summary>
    public class FilePropertiesInfo
    {
        /// <summary>
        /// Возвращает или задаёт имя файла с расширением.
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// Возвращает или задаёт полный путь к файлу.
        /// </summary>
        public string FullPath { get; set; }
        /// <summary>
        /// Возвращает или задаёт размер файла в байтах.
        /// </summary>
        public long SizeBytes { get; set; }
        /// <summary>
        /// Возвращает или задаёт дату и время создания файла.
        /// </summary>
        public DateTime CreationTime { get; set; }
        /// <summary>
        /// Возвращает или задаёт дату и время последнего изменения файла.
        /// </summary>
        public DateTime LastWriteTime { get; set; }
        /// <summary>
        /// Возвращает или задаёт атрибуты файловой системы для файла.
        /// </summary>
        public FileAttributes Attributes { get; set; }
    }

    /// <summary>
    /// Предоставляет операции работы с файловой системой и системными диалогами Windows.
    /// </summary>
    public class FileSystemOperationsService
    {
        private static readonly ILogger _log = Log.ForContext<FileSystemOperationsService>();

        /// <summary>
        /// Создаёт новый каталог с уникальным именем в указанной родительской директории.
        /// </summary>
        /// <param name="parentDirectory">Путь к родительскому каталогу, в котором создаётся папка.</param>
        /// <param name="baseName">Базовое имя создаваемой папки (при совпадении добавляется суффикс вида <c>(2)</c>).</param>
        /// <returns>Полный путь к созданному каталогу.</returns>
        public string CreateFolder(string parentDirectory, string baseName = "Новая папка")
        {
            string targetPath = GetUniquePath(parentDirectory, baseName, isFile: false);
            Directory.CreateDirectory(targetPath);
            _log.Information("Создана папка {Path}", targetPath);
            return targetPath;
        }

        /// <summary>
        /// Создаёт новый пустой текстовый файл с уникальным именем в указанном каталоге.
        /// </summary>
        /// <param name="parentDirectory">Путь к каталогу, в котором создаётся файл.</param>
        /// <param name="baseName">Базовое имя файла без расширения.</param>
        /// <param name="extension">Расширение файла, включая ведущую точку (например, <c>.txt</c>).</param>
        /// <returns>Полный путь к созданному файлу.</returns>
        public string CreateTextFile(string parentDirectory, string baseName = "Новый текстовый документ", string extension = ".txt")
        {
            string targetPath = GetUniquePath(parentDirectory, baseName, isFile: true, extension: extension);
            using (File.Create(targetPath)) { }
            _log.Information("Создан файл {Path}", targetPath);
            return targetPath;
        }

        /// <summary>
        /// Получает свойства указанного каталога и статистику по вложенным в него элементам верхнего уровня.
        /// </summary>
        /// <param name="directoryPath">Путь к анализируемому каталогу.</param>
        /// <returns>Объект <see cref="DirectoryPropertiesInfo"/> со свойствами каталога.</returns>
        /// <exception cref="DirectoryNotFoundException">Выбрасывается, если каталог по пути <paramref name="directoryPath"/> не существует.</exception>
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

        /// <summary>
        /// Получает метаданные и атрибуты указанного файла.
        /// </summary>
        /// <param name="filePath">Путь к файлу.</param>
        /// <returns>Объект <see cref="FilePropertiesInfo"/> со сведениями о файле.</returns>
        /// <exception cref="FileNotFoundException">Выбрасывается, если файл по пути <paramref name="filePath"/> не найден.</exception>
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

        /// <summary>
        /// Упаковывает указанный файл или каталог в ZIP-архив с уникальным именем в родительской директории.
        /// </summary>
        /// <param name="sourcePath">Путь к исходному файлу или каталогу.</param>
        /// <param name="fallbackDirectory">Резервный каталог, используемый при невозможности определить родительскую папку из <paramref name="sourcePath"/>.</param>
        /// <returns>Полный путь к созданному <c>.zip</c>-архиву.</returns>
        /// <exception cref="FileNotFoundException">Выбрасывается, если элемент по пути <paramref name="sourcePath"/> не существует.</exception>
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

        /// <summary>
        /// Копирует файл или каталог в указанную системную папку пользователя.
        /// </summary>
        /// <param name="sourcePath">Путь к копируемому файлу или каталогу.</param>
        /// <param name="folder">Целевая системная папка (например, <see cref="Environment.SpecialFolder.Desktop"/>).</param>
        /// <returns>Полный путь к каталогу назначения.</returns>
        /// <exception cref="FileNotFoundException">Выбрасывается, если элемент по пути <paramref name="sourcePath"/> не найден.</exception>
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

        /// <summary>
        /// Создаёт интернет-ярлык (<c>.url</c>) на указанный файл или каталог в родительской директории.
        /// </summary>
        /// <param name="targetPath">Путь к целевому файлу или каталогу.</param>
        /// <param name="fallbackDirectory">Резервный каталог, используемый если родительский путь из <paramref name="targetPath"/> не определён.</param>
        /// <returns>Полный путь к созданному файлу ярлыка.</returns>
        /// <exception cref="FileNotFoundException">Выбрасывается, если целевой элемент по пути <paramref name="targetPath"/> не существует.</exception>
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

        /// <summary>
        /// Перемещает указанный файл или каталог в Корзину Windows с отображением системных диалогов.
        /// </summary>
        /// <param name="path">Путь к удаляемому файлу или каталогу.</param>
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

        /// <summary>
        /// Копирует или перемещает элемент из <paramref name="sourcePath"/> в каталог <paramref name="targetDirectory"/>.
        /// </summary>
        /// <param name="sourcePath">Путь к исходному файлу или каталогу.</param>
        /// <param name="targetDirectory">Путь к каталогу назначения.</param>
        /// <param name="isCut">Если задано значение <see langword="true"/>, элемент перемещается; если <see langword="false"/> — копируется.</param>
        /// <exception cref="FileNotFoundException">Выбрасывается, если исходный элемент не существует.</exception>
        /// <exception cref="InvalidOperationException">Выбрасывается при попытке вставить элемент в ту же папку или переместить каталог сам в себя.</exception>
        /// <exception cref="IOException">Выбрасывается, если элемент с таким именем уже существует в каталоге назначения.</exception>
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

        /// <summary>
        /// Рекурсивно копирует содержимое каталога <paramref name="sourceDir"/> в <paramref name="destinationDir"/>.
        /// </summary>
        /// <param name="sourceDir">Путь к исходному каталогу.</param>
        /// <param name="destinationDir">Путь к целевому каталогу.</param>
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