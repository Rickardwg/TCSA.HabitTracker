using HabitTracker.Models;
using Microsoft.Data.Sqlite;

namespace HabitTracker.Repositories;

internal class HabitRepository(string connectionString) : IHabitRepository
{
    private readonly string _connectionString = connectionString;

    public IReadOnlyList<Habit> GetAll()
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        using SqliteCommand command = connection.CreateCommand();
        command.CommandText =
            """
            SELECT Id, Name, Unit
            FROM Habits
            ORDER BY Id;
            """;
        using SqliteDataReader reader = command.ExecuteReader();

        List<Habit> habits = [];

        while (reader.Read())
        {
            habits.Add(new Habit
            {
                Id = reader.GetInt32(0),
                Name = reader.GetString(1),
                Unit = reader.GetString(2)
            });
        }

        return habits;
    }

    public bool ExistsByName(string name)
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        connection.CreateCollation("HABIT_NAME", (left, right) =>
            StringComparer.OrdinalIgnoreCase.Compare(left?.Trim(), right?.Trim()));

        using SqliteCommand command = connection.CreateCommand();
        command.CommandText =
            """
            SELECT EXISTS
            (
                SELECT 1
                FROM Habits
                WHERE Name = $name COLLATE HABIT_NAME
            );
            """;

        command.Parameters.AddWithValue("$name", name);

        return (long)command.ExecuteScalar()! == 1;
    }

    public void Add(Habit habit)
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        using SqliteCommand command = connection.CreateCommand();
        command.CommandText =
            """
            INSERT INTO
            Habits (Name, Unit)
            VALUES ($name, $unit)
            """;

        command.Parameters.AddWithValue("$name", habit.Name);
        command.Parameters.AddWithValue("$unit", habit.Unit);

        command.ExecuteNonQuery();
    }
}
