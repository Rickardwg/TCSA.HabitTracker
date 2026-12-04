using HabitTracker.DTOs;
using HabitTracker.Models;
using HabitTracker.Results;
using HabitTracker.Services;
using HabitTracker.Tests.Fakes;

namespace HabitTracker.Tests.Services;

public class HabitTrackingServiceTests
{
    [Fact]
    public void CreateHabit_NewHabit_ReturnsHabitCreatedAndStoresHabit()
    {
        FakeHabitRepository repository = new();
        HabitTrackingService service = new(repository);
        HabitInput input = new("Reading", "pages");

        CreateHabitResult result = service.CreateHabit(input);

        Assert.True(result is HabitCreated);
        Habit habit = Assert.Single(repository.GetAll());
        Assert.Equal("Reading", habit.Name);
        Assert.Equal("pages", habit.Unit);
    }

    [Fact]
    public void CreateHabit_DuplicateName_ReturnsDuplicateHabitNameAndStoresNothing()
    {
        FakeHabitRepository repository = new();
        repository.Add(new Habit { Name = "Reading", Unit = "pages" });
        HabitTrackingService service = new(repository);
        HabitInput input = new("reading", "pages");

        CreateHabitResult result = service.CreateHabit(input);

        DuplicateHabitName? duplicate = result switch
        {
            DuplicateHabitName d => d,
            _ => null
        };
        Assert.NotNull(duplicate);
        Assert.Equal("reading", duplicate.Name);
        Habit habit = Assert.Single(repository.GetAll());
        Assert.Equal("Reading", habit.Name);
    }
}
