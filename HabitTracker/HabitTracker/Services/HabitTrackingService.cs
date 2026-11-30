using HabitTracker.DTOs;
using HabitTracker.Models;
using HabitTracker.Repositories;
using HabitTracker.Results;

namespace HabitTracker.Services;

internal class HabitTrackingService(IHabitRepository habitRepository)
{
    private readonly IHabitRepository _habitRepository = habitRepository;

    public IReadOnlyList<Habit> GetAllHabits()
    {
        return _habitRepository.GetAll();
    }

    public CreateHabitResult CreateHabit(HabitInput input)
    {
        var habit = new Habit { Name = input.Name, Unit = input.Unit };

        if (!_habitRepository.Add(habit))
        {
            return new DuplicateHabitName(input.Name);
        }

        return new HabitCreated();
    }
}
