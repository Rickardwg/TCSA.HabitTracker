using System.Globalization;

namespace HabitTracker.Views.Parsers;

internal static class DateInputParser
{
    public const string TodayCommand = "today";

    public static bool TryParse(string input, out DateOnly date)
    {
        if (string.IsNullOrWhiteSpace(input))
        {
            date = default;
            return false;
        }

        input = input.Trim();

        if (input.Equals(TodayCommand, StringComparison.OrdinalIgnoreCase))
        {
            date = DateOnly.FromDateTime(DateTime.Today);
            return true;
        }

        return DateOnly.TryParseExact(input, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out date);
    }
}
