using HabitTracker.Results;
using HabitTracker.Views;

namespace HabitTracker.Tests.Views;

public class ConsoleViewMessageTests
{
    [Fact]
    public void GetCreateHabitErrorMessage_HabitCreated_ReturnsNull()
    {
        ConsoleView view = new();
        CreateHabitResult result = new HabitCreated();

        string? message = view.GetCreateHabitErrorMessage(result);

        Assert.Null(message);
    }

    [Fact]
    public void GetCreateHabitErrorMessage_DuplicateHabitName_ContainsHabitName()
    {
        ConsoleView view = new();
        CreateHabitResult result = new DuplicateHabitName("Reading");

        string? message = view.GetCreateHabitErrorMessage(result);

        Assert.NotNull(message);
        Assert.Contains("Reading", message);
    }
}
