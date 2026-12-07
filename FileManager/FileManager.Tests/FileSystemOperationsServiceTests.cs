using FileManager.Localization;
using FileManager.Models;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Diagnostics;
using System.IO;

namespace FileManager.Tests
{
    [TestClass]
    public class FileSystemOperationsServiceTests
    {
        private string _tempDir;
        private FileSystemOperationsService _service;

        [TestInitialize]
        public void Setup()
        {
            _tempDir = Path.Combine(Path.GetTempPath(), "FileManagerTests_" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(_tempDir);
            _service = new FileSystemOperationsService();
        }

        [TestCleanup]
        public void Cleanup()
        {
            if (Directory.Exists(_tempDir))
            {
                Directory.Delete(_tempDir, recursive: true);
            }
        }

        [TestMethod]
        public void CreateFolder_CreatesUniqueFoldersWhenNameExists()
        {
            string first = _service.CreateFolder(_tempDir, "ТестПапка");
            string second = _service.CreateFolder(_tempDir, "ТестПапка");

            Assert.IsTrue(Directory.Exists(first));
            Assert.IsTrue(Directory.Exists(second));
            Assert.AreNotEqual(first, second);
            Assert.AreEqual("ТестПапка (2)", Path.GetFileName(second));
        }

        [TestMethod]
        public void CreateTextFile_CreatesFileAndReadsProperties()
        {
            string filePath = _service.CreateTextFile(_tempDir, "Заметка", ".txt");
            File.WriteAllText(filePath, "Привет, мир!");

            var props = _service.GetFileProperties(filePath);

            Assert.IsTrue(File.Exists(filePath));
            Assert.AreEqual("Заметка.txt", props.Name);
            Assert.IsTrue(props.SizeBytes > 0);
        }

        [TestMethod]
        public void PasteItem_CopyAndCutWorkAsExpected()
        {
            string sourceFile = Path.Combine(_tempDir, "source.txt");
            File.WriteAllText(sourceFile, "данные");

            string targetSubDir = _service.CreateFolder(_tempDir, "Целевая");

            // Копирование: оригинал остаётся, копия появляется в целевой папке
            _service.PasteItem(sourceFile, targetSubDir, isCut: false);
            Assert.IsTrue(File.Exists(sourceFile));
            Assert.IsTrue(File.Exists(Path.Combine(targetSubDir, "source.txt")));

            // Вырезание: файл переносится и пропадает из исходной папки
            string moveTargetDir = _service.CreateFolder(_tempDir, "Перенос");
            _service.PasteItem(sourceFile, moveTargetDir, isCut: true);
            Assert.IsFalse(File.Exists(sourceFile));
            Assert.IsTrue(File.Exists(Path.Combine(moveTargetDir, "source.txt")));
        }

        [TestMethod]
        public void ArchiveItem_CreatesZipArchiveForFile()
        {
            string filePath = Path.Combine(_tempDir, "report.txt");
            File.WriteAllText(filePath, "содержимое отчёта");

            string zipPath = _service.ArchiveItem(filePath, _tempDir);

            Assert.IsTrue(File.Exists(zipPath));
            Assert.AreEqual(".zip", Path.GetExtension(zipPath));
        }
    }
}