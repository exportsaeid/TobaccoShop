using System;
using System.Globalization;
using System.Text;

namespace TobaccoShop
{
    /// <summary>
    /// تبدیل و نمایش تاریخ شمسی (جلالی)
    /// </summary>
    public static class PersianDateHelper
    {
        private static readonly PersianCalendar Pc = new PersianCalendar();

        public static string ToLatinDigits(string text)
        {
            if (string.IsNullOrEmpty(text)) return text ?? "";
            var sb = new StringBuilder(text.Length);
            foreach (char ch in text)
            {
                if (ch >= '۰' && ch <= '۹') sb.Append((char)('0' + (ch - '۰')));
                else if (ch >= '٠' && ch <= '٩') sb.Append((char)('0' + (ch - '٠')));
                else sb.Append(ch);
            }
            return sb.ToString();
        }

        public static string ToPersianDate(DateTime dt)
        {
            try
            {
                int y = Pc.GetYear(dt);
                int m = Pc.GetMonth(dt);
                int d = Pc.GetDayOfMonth(dt);
                return y.ToString("0000", CultureInfo.InvariantCulture) + "/"
                    + m.ToString("00", CultureInfo.InvariantCulture) + "/"
                    + d.ToString("00", CultureInfo.InvariantCulture);
            }
            catch
            {
                return dt.ToString("yyyy/MM/dd", CultureInfo.InvariantCulture);
            }
        }

        public static string ToPersianDateTime(DateTime dt)
        {
            try
            {
                return ToPersianDate(dt) + " " + dt.ToString("HH:mm", CultureInfo.InvariantCulture);
            }
            catch
            {
                return dt.ToString("yyyy/MM/dd HH:mm", CultureInfo.InvariantCulture);
            }
        }

        public static string ToPersianLong(DateTime dt)
        {
            try
            {
                int y = Pc.GetYear(dt);
                int m = Pc.GetMonth(dt);
                int d = Pc.GetDayOfMonth(dt);
                string monthName = m switch
                {
                    1 => "فروردین",
                    2 => "اردیبهشت",
                    3 => "خرداد",
                    4 => "تیر",
                    5 => "مرداد",
                    6 => "شهریور",
                    7 => "مهر",
                    8 => "آبان",
                    9 => "آذر",
                    10 => "دی",
                    11 => "بهمن",
                    12 => "اسفند",
                    _ => m.ToString()
                };
                return $"{d} {monthName} {y}";
            }
            catch
            {
                return ToPersianDate(dt);
            }
        }

        public static bool MatchesDateQuery(DateTime dt, string rawQuery)
        {
            if (string.IsNullOrWhiteSpace(rawQuery)) return false;

            string q = ToLatinDigits(rawQuery).Trim()
                .Replace('-', '/').Replace('.', '/').Replace('\\', '/');

            int y = Pc.GetYear(dt);
            int m = Pc.GetMonth(dt);
            int d = Pc.GetDayOfMonth(dt);
            string date = ToPersianDate(dt);
            string loose = y.ToString(CultureInfo.InvariantCulture) + "/"
                + m.ToString(CultureInfo.InvariantCulture) + "/"
                + d.ToString(CultureInfo.InvariantCulture);
            string time = dt.ToString("HH:mm", CultureInfo.InvariantCulture);
            string shown = date + " " + time;

            if (shown.Contains(q) || loose.Contains(q) || ToPersianLong(dt).Contains(rawQuery.Trim()))
                return true;

            string datePart = q;
            string timePart = "";
            int space = q.IndexOf(' ');
            if (space > 0)
            {
                datePart = q.Substring(0, space).Trim();
                timePart = q.Substring(space + 1).Trim();
            }

            if (!string.IsNullOrEmpty(timePart) && !time.StartsWith(timePart) && !time.Contains(timePart))
                return false;

            var parts = datePart.Split('/', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            if (parts.Length == 3
                && int.TryParse(parts[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out int qy)
                && int.TryParse(parts[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out int qm)
                && int.TryParse(parts[2], NumberStyles.Integer, CultureInfo.InvariantCulture, out int qd))
                return qy == y && qm == m && qd == d;

            if (parts.Length == 2
                && int.TryParse(parts[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out qy)
                && int.TryParse(parts[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out qm))
            {
                if (qy >= 1300) return qy == y && qm == m;
                if (qy == m && qm == d) return true;
                if (qm == m && qy == d) return true;
                return false;
            }

            if (parts.Length == 1
                && int.TryParse(parts[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out int n))
            {
                if (n >= 1300) return n == y;
                if (datePart.Contains(':') || timePart.Length > 0) return time.Contains(datePart);
                return n == m || n == d || time.StartsWith(datePart);
            }

            return false;
        }

        /// <summary>
        /// پارس رشته yyyy/MM/dd شمسی به DateTime میلادی (شروع روز)
        /// </summary>
        public static bool TryParsePersianDate(string text, out DateTime result)
        {
            result = DateTime.MinValue;
            if (string.IsNullOrWhiteSpace(text)) return false;
            text = ToLatinDigits(text).Trim().Replace('-', '/').Replace('.', '/');
            var parts = text.Split('/');
            if (parts.Length != 3) return false;
            if (!int.TryParse(parts[0], out int y)) return false;
            if (!int.TryParse(parts[1], out int m)) return false;
            if (!int.TryParse(parts[2], out int d)) return false;
            try
            {
                result = Pc.ToDateTime(y, m, d, 0, 0, 0, 0);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public static DateTime StartOfPersianMonth(DateTime dt)
        {
            int y = Pc.GetYear(dt);
            int m = Pc.GetMonth(dt);
            return Pc.ToDateTime(y, m, 1, 0, 0, 0, 0);
        }

        public static DateTime TodayStart => DateTime.Today;
    }
}
