namespace HabitTracker.Results;

internal sealed record HabitCreated;
internal sealed record DuplicateHabitName(string Name);

internal readonly union CreateHabitResult(HabitCreated, DuplicateHabitName);
