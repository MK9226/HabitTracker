
namespace HabitTracker.Models
{
    /// <summary>
    /// Represents a habit and its tracking period.
    /// </summary>
    public class Goal
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Emoji { get; set; } = string.Empty;
        public int TargetDays { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public List<DayItem> Days { get; set; } = new();

    }
}
