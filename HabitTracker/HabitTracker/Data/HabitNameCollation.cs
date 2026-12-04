using Microsoft.Data.Sqlite;

namespace HabitTracker.Data;

internal static class HabitNameCollation
{
    public const string Name = "HABIT_NAME";
    public static void Register(SqliteConnection connection)
    {
        connection.CreateCollation(Name, (left, right) => StringComparer.OrdinalIgnoreCase.Compare(left?.Trim(), right?.Trim()));
    }
}
