using System.Collections.Generic;
using System.Windows.Input;

/// <summary>
/// Преобразует события нажатия клавиш WPF в читаемые текстовые обозначения горячих клавиш (например, <c>Ctrl+C</c>, <c>F5</c>, <c>=</c>).
/// </summary>
public static class KeyGestureFormatter
{
    /// <summary>
    /// Пытается сформировать строковое представление комбинации клавиш и модификаторов по событию <see cref="KeyEventArgs"/>.
    /// </summary>
    /// <param name="e">Аргументы события нажатия клавиши.</param>
    /// <param name="gestureText">
    /// При успешном преобразовании содержит отформатированную строку сочетания (например, <c>Ctrl+Shift+A</c>)
    /// или пустую строку для клавиш <see cref="Key.Back"/> и <see cref="Key.Delete"/>.
    /// </param>
    /// <returns>
    /// <see langword="true"/>, если нажатие распознано как допустимый жест или команда очистки;
    /// <see langword="false"/>, если нажаты только модификаторы или клавиша не поддерживается.
    /// </returns>
    public static bool TryFormatKeyDown(KeyEventArgs e, out string gestureText)
    {
        gestureText = null;
        if (e == null) return false;

        Key key = e.Key == Key.System ? e.SystemKey : e.Key;

        // Игнорируем нажатие самих клавиш-модификаторов, пока не нажата основная клавиша
        if (key == Key.None ||
            key == Key.LeftCtrl || key == Key.RightCtrl ||
            key == Key.LeftAlt || key == Key.RightAlt ||
            key == Key.LeftShift || key == Key.RightShift ||
            key == Key.LWin || key == Key.RWin ||
            key == Key.System)
        {
            return false;
        }

        // По желанию: Esc можно использовать для отмены/сброса, Backspace/Delete — для очистки
        if (key == Key.Back || key == Key.Delete)
        {
            gestureText = string.Empty;
            return true;
        }

        var parts = new List<string>();
        ModifierKeys modifiers = Keyboard.Modifiers;

        if ((modifiers & ModifierKeys.Control) == ModifierKeys.Control)
            parts.Add("Ctrl");
        if ((modifiers & ModifierKeys.Alt) == ModifierKeys.Alt)
            parts.Add("Alt");
        if ((modifiers & ModifierKeys.Shift) == ModifierKeys.Shift)
            parts.Add("Shift");

        string keyName = FormatKey(key);
        if (string.IsNullOrEmpty(keyName))
            return false;

        parts.Add(keyName);
        gestureText = string.Join("+", parts);
        return true;
    }

    /// <summary>
    /// Приводит значение перечисления <see cref="Key"/> к стандартизированному имени клавиши или символу.
    /// </summary>
    /// <param name="key">Код нажатой клавиши.</param>
    /// <returns>Строковое имя клавиши или символ для отображения в сочетании.</returns>
    private static string FormatKey(Key key)
    {
        switch (key)
        {
            case Key.OemPlus:
                return "=";
            case Key.OemMinus:
                return "-";
            case Key.OemComma:
                return ",";
            case Key.OemPeriod:
                return ".";
            case Key.OemQuestion:
                return "/";
            case Key.OemPipe:
                return "\\";
            case Key.OemOpenBrackets:
                return "[";
            case Key.OemCloseBrackets:
                return "]";
            case Key.OemSemicolon:
                return ";";
            case Key.OemQuotes:
                return "'";
            case Key.OemTilde:
                return "`";
            case Key.Return:
                return "Enter";
            case Key.Space:
                return "Space";
            case Key.Escape:
                return "Esc";
            case Key.Prior:
                return "PageUp";
            case Key.Next:
                return "PageDown";
            default:
                if (key >= Key.D0 && key <= Key.D9)
                    return ((int)(key - Key.D0)).ToString();
                if (key >= Key.NumPad0 && key <= Key.NumPad9)
                    return ((int)(key - Key.NumPad0)).ToString();
                return key.ToString();
        }
    }
}