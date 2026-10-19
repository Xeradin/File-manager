using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.RegularExpressions;
using System.IO;

namespace FileManager.Models
{
    public static class ValidationService
    {
        // Шаблон полного пути
        private static readonly Regex WindowsPathRegex = new Regex(
            @"^[a-zA-Z]:\\?(?:[^\\/:*?""<>|\r\n]+\\?)*$",
            RegexOptions.Compiled | RegexOptions.IgnoreCase
        );

        /// <summary>
        /// Проверка корректности формата пути Windows
        /// </summary>
        public static bool IsValidPathFormat(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                return false;

            return WindowsPathRegex.IsMatch(filePath.Trim());
        }
    }
}