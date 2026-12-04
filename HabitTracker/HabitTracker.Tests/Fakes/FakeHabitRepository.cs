using HabitTracker.Models;
using HabitTracker.Repositories;

namespace HabitTracker.Tests.Fakes;

internal class FakeHabitRepository : IHabitRepository
{
    private readonly List<Habit> _habits = [];

    public IReadOnlyList<Habit> GetAll()
    {
        return _habits;
    }

    public bool Add(Habit habit)
    {
        if (_habits.Any(h => string.Equals(h.Name.Trim(), habit.Name.Trim(), StringComparison.OrdinalIgnoreCase)))
        {
            return false;
        }

        _habits.Add(habit);
        return true;
    }
}
