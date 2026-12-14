using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.RegularExpressions;
using System.IO;

namespace FileManager.Models
{
    /// <summary>
    /// Предоставляет методы валидации входных данных файлового менеджера.
    /// </summary>
    public static class ValidationService
    {
        /// <summary>
        /// Скомпилированное регулярное выражение для проверки формата полного пути в Windows (буква диска и сегменты без запрещённых символов).
        /// </summary>
        private static readonly Regex WindowsPathRegex = new Regex(
            @"^[a-zA-Z]:\\?(?:[^\\/:*?""<>|\r\n]+\\?)*$",
            RegexOptions.Compiled | RegexOptions.IgnoreCase
        );

        /// <summary>
        /// Проверяет корректность формата полного пути в Windows.
        /// </summary>
        /// <param name="filePath">Проверяемая строка пути.</param>
        /// <returns><see langword="true"/>, если путь не пуст и соответствует формату Windows; иначе <see langword="false"/>.</returns>
        public static bool IsValidPathFormat(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                return false;

            return WindowsPathRegex.IsMatch(filePath.Trim());
        }
    }
}