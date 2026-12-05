using HabitTracker.Models;
using Microsoft.Data.Sqlite;

namespace HabitTracker.Repositories;

internal class HabitLogRepository(string connectionString) : IHabitLogRepository
{
    private readonly string _connectionString = connectionString;

    public IReadOnlyList<HabitLog> GetByHabit(int habitId)
    {
        using SqliteConnection connection = new(_connectionString);
        connection.Open();

        using SqliteCommand command = connection.CreateCommand();
        command.CommandText =
            """
            SELECT Id, Date, Quantity
            FROM HabitLogs
            WHERE HabitId = $habitId
            ORDER BY Date DESC;
            """;

        command.Parameters.AddWithValue("$habitId", habitId);

        using SqliteDataReader reader = command.ExecuteReader();

        List<HabitLog> logs = [];

        while (reader.Read())
        {
            logs.Add(new HabitLog
            {
                Id = reader.GetInt32(0),
                HabitId = habitId,
                Date = DateOnly.Parse(reader.GetString(1)),
                Quantity = reader.GetDouble(2)
            });
        }

        return logs;
    }

    public bool Add(HabitLog log)
    {
        using SqliteConnection connection = new(_connectionString);
        connection.Open();

        using SqliteCommand command = connection.CreateCommand();
        command.CommandText =
            """
            INSERT INTO
            HabitLogs (HabitId, Date, Quantity)
            VALUES ($habitId, $date, $quantity)
            ON CONFLICT DO NOTHING
            """;

        command.Parameters.AddWithValue("$habitId", log.HabitId);
        command.Parameters.AddWithValue("$date", log.Date);
        command.Parameters.AddWithValue("$quantity", log.Quantity);

        return command.ExecuteNonQuery() == 1;
    }
}
