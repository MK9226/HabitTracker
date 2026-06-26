using HabitTracker.Models;
using HabitTracker.Helpers;
using HabitTracker.Services;
using HabitTracker.Views.UserControls;
using System.Collections.ObjectModel;
using System.Windows.Input;
using HabitTracker.Views.Dialogs;

namespace HabitTracker.ViewModels
{
    /// <summary>
    /// Main application ViewModel.
    /// Handles navigation, habit management,
    /// statistics, and week selection.
    /// </summary>
    public class MainViewModel : BaseViewModel
    {
        #region Fields

        private readonly DatabaseService _databaseService = new DatabaseService();
        private object _currentView;
        private DateTime _selectedDate = DateTime.Today;

        #endregion

        #region Collections
        public ObservableCollection<GoalItemViewModel> Goals { get; } =
            new ObservableCollection<GoalItemViewModel>();
        public ObservableCollection<WeekDayModel> WeekDays { get; } =
            new ObservableCollection<WeekDayModel>();

        #endregion

        #region Singleton
        public static MainViewModel Instance { get; private set; }

        #endregion

        #region Navigation Properties
        public object CurrentView
        {
            get => _currentView;
            set
            {
                _currentView = value;
                OnPropertyChanged();
            }
        }

        public DateTime SelectedDate
        {
            get => _selectedDate;
            set
            {
                _selectedDate = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(CurrentMonth));
                LoadCurrentWeek();
            }
        }
        public string CurrentMonth => SelectedDate.ToString("MMMM yyyy");

        #endregion

        #region Statistics Properties

        public int TotalGoals => Goals.Count;
        public int CompletedDays => Goals.Sum(g => g.Days.Count(d => d.IsDone));
        public int TotalDays => Goals.Sum(g => g.Days.Count);
        public int OverallProgress
        {
            get
            {
                if (TotalDays == 0) return 0;

                return (int)Math.Round(
                    CompletedDays / (double)TotalDays * 100);
            }
        }
        public int Completedhabits => Goals.Count(g => g.Progress == 100);
        public int AverageProgress
        {
            get
            {
                if (Goals.Count == 0) return 0;

                return (int)Math.Round(Goals.Average(g => g.Progress));
            }
        }
        public int BestStreak
        {
            get
            {
                if (Goals.Count == 0)
                    return 0;

                return Goals.Max(g => g.Streak);
            }
        }
        #endregion

        #region Commands
        public ICommand ShowDashboardCommand { get; }
        public ICommand ShowStatisticsCommand { get; }
        public ICommand ShowSettingsCommand { get; }
        public ICommand PreviousWeekCommand { get; }
        public ICommand NextWeekCommand { get; }
        public ICommand SelectDayCommand { get; }
        public ICommand OpenAddHabitCommand { get; }

        #endregion

        #region Constructor
        public MainViewModel()
        {
            Instance = this;

            //Navigation Commands
            ShowDashboardCommand = 
                new RelayCommand(_ =>
                {
                    var dashboardView = new DashboardView();
                    dashboardView.DataContext = this;
                    CurrentView = dashboardView;
                });

            ShowStatisticsCommand = new RelayCommand
                (_ =>
                {
                    var view = new StatisticsView();
                    view.DataContext = this;
                    CurrentView = view;
                }
               );

            ShowSettingsCommand = 
                new RelayCommand(_ =>
                {
                    var view = new SettingsView();
                    view.DataContext = this;
                    CurrentView = view;
                }
               ); 

            // Week Navigation Commands

            PreviousWeekCommand = new RelayCommand(_ =>
            {
                SelectedDate = SelectedDate.AddDays(-7);
            });

            NextWeekCommand = new RelayCommand(_ =>
            {
                SelectedDate = SelectedDate.AddDays(7);
            });

            SelectDayCommand = new RelayCommand(SelectDay);

            // Habit Commands

            OpenAddHabitCommand = new RelayCommand(OpenAddHabit);

            // Load data from the database
            var goalsFromDb = _databaseService.LoadGoals();

            foreach (var goal in goalsFromDb)
                Goals.Add(new GoalItemViewModel(goal, this));

            // Initialize week selector

            LoadCurrentWeek();

            // Load default page

            ShowDashboard();

            // Calcuate initial statistics

            RefreshStatistics();

        }

        #endregion

        #region Public Methods
        public void RefreshStatistics()
        {
            OnPropertyChanged(nameof(TotalGoals));
            OnPropertyChanged(nameof(CompletedDays));
            OnPropertyChanged(nameof(TotalDays));
            OnPropertyChanged(nameof(OverallProgress));

            OnPropertyChanged(nameof(Completedhabits));
            OnPropertyChanged(nameof(AverageProgress));
            OnPropertyChanged(nameof(BestStreak));
        }

        #endregion

        #region Private Methods

        private void SelectDay(object parameter)
        {
            foreach (var goal in Goals)
            {
                goal.NotifySelectedDateChanged();
            }
        }

        private void OpenAddHabit()
        {
            var dialog = new AddHabitDialog();

            if (dialog.ShowDialog() == true)
            {
                var startDate = DateTime.Today;

                var goal = new Goal
                {
                    Name = dialog.HabitName,
                    Emoji = dialog.HabitEmoji,
                    TargetDays = dialog.TargetDays,
                    StartDate = startDate,
                    EndDate = startDate.AddDays(dialog.TargetDays - 1)
                };

                for (int i = 0; i < dialog.TargetDays; i++)
                {
                    goal.Days.Add(new DayItem
                    {
                        Date = startDate.AddDays(i),
                        IsDone = false
                    });
                }

                Goals.Add(new GoalItemViewModel(goal, this));
                _databaseService.SaveGoal(goal);
                RefreshStatistics();
            }
        }

        private void LoadCurrentWeek()
        {
            WeekDays.Clear();

            int daysFromMonday = ((int)SelectedDate.DayOfWeek + 6) % 7;

            DateTime monday = SelectedDate.AddDays(-daysFromMonday);

            for (int i = 0; i < 7; i++)
            {
                var currentDay = monday.AddDays(i);

                WeekDays.Add(new WeekDayModel
                {
                    DayName = currentDay.ToString("ddd"),
                    DayNumber = currentDay.Day,
                    Date = currentDay,
                    IsToday = currentDay.Date == DateTime.Today,
                    IsSelected = currentDay.Date == SelectedDate.Date
                });
            }
        }

        private void ShowDashboard()
        {
            var dashboardView = new DashboardView();

            // Set the DataContext of the DashboardView to this MainViewModel
            dashboardView.DataContext = this;
            CurrentView = dashboardView;
        }

        #endregion
    }
}
