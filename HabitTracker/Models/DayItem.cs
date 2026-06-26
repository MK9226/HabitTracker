using HabitTracker.Helpers;

namespace HabitTracker.Models
{
    /// <summary>
    /// Represents a single habit day and its completion status.
    /// </summary>
    public class DayItem : BaseViewModel
    {
        public DateTime Date { get; set; }

        private bool _isDone;

        public bool IsDone
        {
            get => _isDone;
            set
            {
                if (_isDone == value)
                    return;

                _isDone = value;
                OnPropertyChanged();

            }
        }

    }
}
