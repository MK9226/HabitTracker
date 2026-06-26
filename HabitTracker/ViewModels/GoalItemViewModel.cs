using HabitTracker.Models;
using HabitTracker.Helpers;
using HabitTracker.Services;
using System.Collections.ObjectModel;
using System.Windows.Input;
using System.Linq;
using System.Xml;
using System.Windows.Data;

namespace HabitTracker.ViewModels
{
    /// <summary>
    /// ViewModel representing a single habit card.
    /// Handles progress, streaks, completion status,
    /// editing and deletion.
    /// </summary>
    public class GoalItemViewModel : BaseViewModel
    {
        #region Fields

        private readonly MainViewModel _mainViewModel;

        private readonly DatabaseService _databaseService = new DatabaseService();

        private readonly Goal _goal;

        #endregion

        #region Commands
        public ICommand DeleteCommand { get; }
        public ICommand EditCommand { get; }

        #endregion

        #region Properties
        public string DisplayName => $"{_goal.Emoji} {_goal.Name}";
        public string DateRange => $"{_goal.StartDate:dd.MM.yyyy} - {_goal.EndDate:dd.MM.yyyy}";
        public string RemainingDays => $"{Days.Count(d => d.Date.Date <= DateTime.Today &&
                                             !d.IsDone)} missed days";
        public int TargetDays => _goal.TargetDays;
        public ObservableCollection<DayItem> Days { get; }

        public bool IsSelectedDateCompleted
        {
            get
            {
                var selectedDate = MainViewModel.Instance.SelectedDate.Date;

                var day = Days.FirstOrDefault(d => d.Date.Date == selectedDate);

                return day?.IsDone ?? false;
            }

            set
            {
                var selectedDate = MainViewModel.Instance.SelectedDate.Date;
                var day = Days.FirstOrDefault(d => d.Date.Date == selectedDate);
               
                if (day == null)
                    return;

                if(day.IsDone == value)
                    return;

                day.IsDone = value;

                _databaseService.UpdateDay(_goal.Id,
                    day.Date,
                    value);

                OnPropertyChanged();

                OnPropertyChanged(nameof(Progress));
                OnPropertyChanged(nameof(Streak));
                OnPropertyChanged(nameof(RemainingDays));

                _mainViewModel.RefreshStatistics();

            }
        }

        public int Progress
        {
            get
            {
                if (Days.Count == 0)
                    return 0;

                int completed = Days.Count(d => d.IsDone);

                return (int)Math.Round(
                    completed / (double)Days.Count * 100);
            }
        }

        public int Streak
        {
            get
            {
                int streak = 0;

                foreach (var day in Days.Where(d => d.Date.Date <= DateTime.Today)
                    .OrderByDescending(d => d.Date))
                {
                    if (day.IsDone)
                        streak++;
                    else
                        break;
                }

                return streak;
            }
        }

        #endregion

        #region Constructor
        public GoalItemViewModel(Goal goal, MainViewModel mainViewModel)
        {
            _goal = goal;
            _mainViewModel = mainViewModel;

            DeleteCommand = new RelayCommand(DeleteGoal);

            EditCommand = new RelayCommand(EditGoal);

            Days = new ObservableCollection<DayItem>(_goal.Days);

            for (int i = 0; i < Days.Count; i++)
            {
                int dayIndex = i; // Capture the current index for the closure

                Days[i].PropertyChanged += (s, e) =>
                {
                    if (e.PropertyName == nameof(DayItem.IsDone))
                    {
                        OnPropertyChanged(nameof(Progress));
                        OnPropertyChanged(nameof(Streak));
                        OnPropertyChanged(nameof(RemainingDays));
                        OnPropertyChanged(nameof(IsSelectedDateCompleted));

                        _databaseService.UpdateDay(_goal.Id,
                            Days[dayIndex].Date ,
                            Days[dayIndex].IsDone);
                    }
                };
            }

            _mainViewModel.RefreshStatistics();

        }

        #endregion

        #region Public Methods
        public void NotifySelectedDateChanged()
        {
            OnPropertyChanged(nameof(IsSelectedDateCompleted));
        }

        #endregion

        #region Private Methods
        private void DeleteGoal()
        {
            _databaseService.DeleteGoal(_goal.Id);
            _mainViewModel.Goals.Remove(this);
            _mainViewModel.RefreshStatistics();
        }

        private void EditGoal()
        {
            string newName = Microsoft.VisualBasic.Interaction.InputBox
                ("Edit Goal Name:", "Edit Goal", _goal.Name);

            if (!string.IsNullOrWhiteSpace(newName))
            {
                _goal.Name = newName;
                _databaseService.UpdateGoal(_goal);
                OnPropertyChanged(nameof(DisplayName));
                _mainViewModel.RefreshStatistics() ;
            }
        }

        #endregion

    }
}
