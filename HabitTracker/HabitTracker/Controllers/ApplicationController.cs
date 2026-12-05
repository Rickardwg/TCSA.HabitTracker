using HabitTracker.DTOs;
using HabitTracker.Models;
using HabitTracker.Results;
using HabitTracker.Services;
using HabitTracker.Views;
using HabitTracker.Views.MenuActions;

namespace HabitTracker.Controllers;

internal class ApplicationController(HabitTrackingService service, ConsoleView view)
{
    private readonly HabitTrackingService _service = service;
    private readonly ConsoleView _view = view;

    public void Run()
    {
        while (true)
        {
            MainMenuAction action = _view.ShowMainMenu();

            switch (action)
            {
                case MainMenuAction.ViewHabits:
                    ManageHabits();
                    break;

                case MainMenuAction.ViewLogs:
                    break;

                case MainMenuAction.Exit:
                    return;
            }
        }
    }

    private void ManageHabits()
    {
        string? statusMessage = null;

        while (true)
        {
            IReadOnlyList<Habit> habits = _service.GetAllHabits();

            _view.DisplayHabits(habits, statusMessage);
            statusMessage = null;

            HabitMenuAction action = _view.ShowHabitMenu();

            switch (action)
            {
                case HabitMenuAction.Create:
                    HabitInput? input = _view.ShowCreateHabitForm();

                    if (input is null)
                    {
                        break;
                    }

                    CreateHabitResult result = _service.CreateHabit(input);
                    statusMessage = _view.GetCreateHabitErrorMessage(result);

                    break;

                case HabitMenuAction.Edit:
                    break;

                case HabitMenuAction.Delete:
                    break;

                case HabitMenuAction.Back:
                    return;
            }
        }
    }
}
