using HabitTracker.Models;

namespace HabitTracker.Repositories;

internal interface IHabitLogRepository
{
    public IReadOnlyList<HabitLog> GetByHabit(int habitId);

    public bool Add(HabitLog log);
}
