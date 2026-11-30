using HabitTracker.Models;

namespace HabitTracker.Repositories;

internal interface IHabitRepository
{
    public IReadOnlyList<Habit> GetAll();

    public bool ExistsByName(string name);

    public void Add(Habit habit);
}
