using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;

namespace HOxxConsole.DataTypes.Formatters
{
    public class RichTextFormatter : IFormatProvider, ICustomFormatter
    {
        private readonly Dictionary<string, string> _customTemplates;
        private static readonly Regex TemplateRegex = new(@"\{\{(.*?)}}", RegexOptions.Compiled);

        public RichTextFormatter(Dictionary<string, string> customTemplates = null)
        {
            _customTemplates = customTemplates ?? new();
        }

        public object GetFormat(Type formatType) =>
            formatType == typeof(ICustomFormatter) ? this : null;

        public string Format(string format, object arg, IFormatProvider formatProvider)
        {
            // Используем базовый провайдер для форматирования, если потребуется
            var baseProvider = CultureInfo.InvariantCulture;

            // Null обрабатываем сразу
            if (arg == null)
                return WrapColor("null", "red");

            // Если нет форматирования — просто возвращаем как есть
            if (string.IsNullOrEmpty(format))
                return FormatValue(arg, null, baseProvider);

            // Разбор пользовательского формата: [format]:[color]
            string valueFormat = null;
            string color = null;

            var parts = format.Split(':');
            if (parts.Length == 1)
            {
                if (IsColor(parts[0]))
                    color = parts[0];
                else
                    valueFormat = parts[0];
            }
            else if (parts.Length == 2)
            {
                valueFormat = string.IsNullOrWhiteSpace(parts[0]) ? null : parts[0];
                color = string.IsNullOrWhiteSpace(parts[1]) ? null : parts[1];
            }
            else
            {
                // Третья часть = ошибка
                return WrapColor($"Invalid format: {format}", "red");
            }

            var result = FormatValue(arg, valueFormat, baseProvider);
            return color != null ? WrapColor(result, color) : result;
        }

        private string FormatValue(object arg, string valueFormat, IFormatProvider provider)
        {
            if (arg is IFormattable formattable)
                return formattable.ToString(valueFormat, provider);

            return arg.ToString();
        }

        private static string WrapColor(string value, string color) =>
            $"<color={color}>{value}</color>";

        private static bool IsColor(string value) =>
            Regex.IsMatch(value, @"^#?[0-9a-fA-F]{6}$") || Regex.IsMatch(value, @"^[a-zA-Z]+$");

        public string FormatString(string format, params object[] args)
        {
            if (string.IsNullOrEmpty(format))
                return format;

            // Обработка {{template}}
            format = TemplateRegex.Replace(format, match =>
            {
                var key = match.Groups[1].Value;
                return _customTemplates.TryGetValue(key, out var value) ? value : match.Value;
            });

            return string.Format(this, format, args);
        }
    }
}