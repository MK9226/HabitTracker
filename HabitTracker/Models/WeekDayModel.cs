
using HabitTracker.Helpers;

namespace HabitTracker.Models
{
    /// <summary>
    /// Represents a day displayed in the week selector.
    /// </summary>
    public class WeekDayModel : BaseViewModel
    {
        public string DayName { get; set; } = string.Empty;
        public int DayNumber { get; set; }
        public bool IsToday { get; set; }
        public bool IsSelected { get; set; }
        public DateTime Date { get; set; }
    }
}
