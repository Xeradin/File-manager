using FileManager.Localization;
using FileManager.Models;
using FileManager.ViewModels;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.IO;
using System.Linq;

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
        public void PasteItem_CopyDirectoryRecursively()
        {
            string sourceDir = Path.Combine(_tempDir, "ИсточникПапка");
            Directory.CreateDirectory(sourceDir);
            File.WriteAllText(Path.Combine(sourceDir, "inner.txt"), "внутри");

            string targetRoot = Path.Combine(_tempDir, "Назначение");
            Directory.CreateDirectory(targetRoot);

            _service.PasteItem(sourceDir, targetRoot, isCut: false);

            string copiedDir = Path.Combine(targetRoot, "ИсточникПапка");
            Assert.IsTrue(Directory.Exists(sourceDir));
            Assert.IsTrue(Directory.Exists(copiedDir));
            Assert.IsTrue(File.Exists(Path.Combine(copiedDir, "inner.txt")));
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
        public void SettingsConfig_CreateDefaultHotkeys_ContainsExpectedGestures()
        {
            var hotkeys = SettingsConfig.CreateDefaultHotkeys();

            Assert.IsNotNull(hotkeys);
            Assert.IsTrue(hotkeys.Count >= 5);
            Assert.IsTrue(hotkeys.Any(h => h.ActionKey == "Rename" && h.Gesture == "F2"));
            Assert.IsTrue(hotkeys.Any(h => h.ActionKey == "Copy" && h.Gesture == "Ctrl+C"));
            Assert.IsTrue(hotkeys.Any(h => h.ActionKey == "Paste" && h.Gesture == "Ctrl+V"));
            Assert.IsTrue(hotkeys.Any(h => h.ActionKey == "CopyActivePath" && h.Gesture == "="));
            Assert.IsTrue(hotkeys.Any(h => h.ActionKey == "MoveFromActivePane" && h.Gesture == "F5"));
        }

        [TestMethod]
        public void HotkeyItem_Clone_CreatesIndependentCopy()
        {
            var original = new HotkeyItem
            {
                ActionKey = "Rename",
                ActionName = "Переименовать",
                Gesture = "F2"
            };

            var clone = original.Clone();
            clone.Gesture = "F3";
            clone.ActionName = "Изменённый";

            Assert.AreEqual("F2", original.Gesture);
            Assert.AreEqual("Переименовать", original.ActionName);
        }

        [TestMethod]
        public void MainViewModel_SinglePanelMode_ResetsRightActiveSideToLeft()
        {
            var vm = new MainViewModel
            {
                IsDualPanelMode = true,
                ActivePaneSide = "Right"
            };

            vm.IsDualPanelMode = false;

            Assert.IsFalse(vm.IsDualPanelMode);
            Assert.IsFalse(vm.IsRightPanelVisible);
            Assert.AreEqual("Left", vm.ActivePaneSide);
        }

        [TestMethod]
        public void MainViewModel_TryExecuteHotkey_BlocksCrossPaneMoveInSinglePanelMode()
        {
            var vm = new MainViewModel
            {
                IsDualPanelMode = false,
                ActivePaneSide = "Left"
            };

            bool executed = vm.TryExecuteHotkey("F5", vm.LeftPanel);

            Assert.IsFalse(executed);
        }

        [TestMethod]
        public void MainViewModel_TryExecuteHotkey_ReturnsFalseForUnknownGesture()
        {
            var vm = new MainViewModel();

            bool executed = vm.TryExecuteHotkey("Ctrl+Shift+Alt+Z", vm.LeftPanel);

            Assert.IsFalse(executed);
        }

        [TestMethod]
        public void Localization_SetCulture_SwitchesBetweenRuAndEn()
        {
            FileManagerLocalization.Instance.SetCulture("en-US");
            string enClear = FileManagerLocalization.T("Menu_Clear");

            FileManagerLocalization.Instance.SetCulture("ru-RU");
            string ruClear = FileManagerLocalization.T("Menu_Clear");

            Assert.IsFalse(string.IsNullOrWhiteSpace(enClear));
            Assert.IsFalse(string.IsNullOrWhiteSpace(ruClear));
            Assert.AreNotEqual(enClear, ruClear);
        }

        [TestMethod]
        public void GetFileProperties_ExistingFile_ReturnsNonEmptyNameAndPath()
        {
            string filePath = Path.Combine(_tempDir, "sample.log");
            File.WriteAllText(filePath, "line 1\nline 2");

            var props = _service.GetFileProperties(filePath);

            Assert.IsNotNull(props);
            Assert.AreEqual("sample.log", props.Name);
            Assert.AreEqual(filePath, props.FullPath);
            Assert.IsTrue(props.SizeBytes >= 10);
        }

    }
}
