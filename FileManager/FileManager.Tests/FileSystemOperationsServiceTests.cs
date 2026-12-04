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
        [TestMethod]
        public void Localization_FormatsStringsAndReport()
        {
            string ruMenu = FileManagerLocalization.GetDictionaryString("Menu", "ru-RU");
            string enMenu = FileManagerLocalization.GetDictionaryString("Menu", "en-US");

            string ruGreeting = FileManagerLocalization.GetGreetingFromResource("ru-RU");
            string enGreeting = FileManagerLocalization.GetGreetingFromResource("en-US");

            string usReport = FileManagerLocalization.FormatFinancialReport(12345.67m, new DateTime(2026, 11, 30), 0.254, "en-US");
            string deReport = FileManagerLocalization.FormatFinancialReport(12345.67m, new DateTime(2026, 11, 30), 0.254, "de-DE");

            Debug.WriteLine("=== Greetings ===");
            Debug.WriteLine(ruGreeting);
            Debug.WriteLine(enGreeting);
            Debug.WriteLine("=== Menus ===");
            Debug.WriteLine(ruMenu);
            Debug.WriteLine(enMenu);
            Debug.WriteLine("=== Reports ===");
            Debug.WriteLine(usReport);
            Debug.WriteLine(deReport);

            Assert.AreNotEqual(ruMenu, enMenu);
            Assert.IsFalse(string.IsNullOrWhiteSpace(ruGreeting));
            Assert.IsFalse(string.IsNullOrWhiteSpace(enGreeting));
            Assert.AreNotEqual(usReport, deReport);
        }
    }
}