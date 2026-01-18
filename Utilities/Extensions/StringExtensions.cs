using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Utilities.Extensions
{
    public static class StringExtensions
    {
        // URL dostu yapıdır, türkçe karakterleri ingilizce karşılıklarına çevirir.
        public static string ToSlug(this string text)
        {
            // Türkçe karakterler kendi formatında küçülsün.
            text = text.Trim().ToLowerInvariant();

            if (string.IsNullOrEmpty(text)) return string.Empty;

            text = text.Replace("ı", "i")
                       .Replace("ş", "s")
                       .Replace("ç", "c")
                       .Replace("ö", "o")
                       .Replace("ü", "u")
                       .Replace("ğ", "g");

            text = Regex.Replace(text, @"[^a-z0-9\s-]", "");

            text = text.Trim();

            text = Regex.Replace(text, @"\s+", "-");
            text = Regex.Replace(text, @"-+", "-");

            return text.Trim('-');
        }

        public static int ToSafeInt(this string? text, int defaultValue = 0)
        {
            if (!string.IsNullOrWhiteSpace(text))
            {
                return int.TryParse(text, out int result) ? result : defaultValue;
            }

            return defaultValue;
        }

        public static string Truncate(this string? text, int maxLength)
        {
            if (string.IsNullOrWhiteSpace(text)) return string.Empty;

            if (maxLength > 3 && text.Length > maxLength - 3)
            {
                return $"{text[..(maxLength - 3)]}...";
            }
            else
            {
                return text;
            }
        }
    }
}
