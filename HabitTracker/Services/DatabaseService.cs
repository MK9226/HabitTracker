using Microsoft.Data.Sqlite;
using HabitTracker.Models;
using System.Configuration;

namespace HabitTracker.Services
{
    /// <summary>
    /// Handles all SQLite database operations
    /// for habits and habit days.
    /// </summary>
    public class DatabaseService
    {
        private readonly string _connectionString =
            ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;

        public DatabaseService()
        {
            InitializeDatabase();
        }

        /// <summary>
        /// Creates database tables if they do not exist.
        /// </summary>
        private void InitializeDatabase()
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            var command = connection.CreateCommand();

            command.CommandText = @"
                CREATE TABLE IF NOT EXISTS Goals (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name TEXT NOT NULL,
                    Emoji TEXT NOT NULL,
                    TargetDays INTEGER NOT NULL,
                    StartDate TEXT NOT NULL,
                    EndDate TEXT
                );
               CREATE TABLE IF NOT EXISTS Days(
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    GoalId INTEGER NOT NULL,
                    HabitDate TEXT NOT NULL,
                    IsDone INTEGER NOT NULL);";

            command.ExecuteNonQuery();

        }

        /// <summary>
        /// Saves a habit and all associated days.
        /// </summary>
        /// <param name="goal"></param>
        public void SaveGoal(Goal goal)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            using var command = connection.CreateCommand();

            command.CommandText = @"INSERT INTO 
                Goals (Name, Emoji, TargetDays, StartDate, EndDate) 
                VALUES (@name, @emoji, @targetDays, @startDate, @endDate)";

            command.Parameters.AddWithValue("@name", goal.Name);
            command.Parameters.AddWithValue("@emoji", goal.Emoji);
            command.Parameters.AddWithValue("@targetDays", goal.TargetDays);
            command.Parameters.AddWithValue("@startDate", 
                goal.StartDate.ToString("yyyy-MM-dd"));
            command.Parameters.AddWithValue("@endDate", 
                goal.EndDate?.ToString("yyyy-MM-dd"));

            command.ExecuteNonQuery();

            // retrieve the last inserted row id via SQLite function.
            using var lastIdCmd = connection.CreateCommand();
            lastIdCmd.CommandText = "SELECT last_insert_rowid();";

            goal.Id = Convert.ToInt32(lastIdCmd.ExecuteScalar());

            foreach (var day in goal.Days)
            {
                using var dayCmd = connection.CreateCommand();

                dayCmd.CommandText = @"INSERT INTO 
                    Days (GoalId, HabitDate, IsDone) 
                    VALUES (@goalId, @habitDate, @isDone)";

                dayCmd.Parameters.AddWithValue("@goalId", goal.Id);
                dayCmd.Parameters.AddWithValue("@habitDate", 
                    day.Date.ToString("yyyy-MM-dd"));
                dayCmd.Parameters.AddWithValue("@isDone", day.IsDone ? 1 : 0);

                dayCmd.ExecuteNonQuery();
            }

        }

        /// <summary>
        /// Loads all habits from the database.
        /// </summary>
        public List<Goal> LoadGoals()
        {
            var goals = new List<Goal>();

            using var connection = new SqliteConnection(_connectionString);

            connection.Open();

            var command = connection.CreateCommand();

            command.CommandText = @"SELECT 
                                    Id, 
                                    Name, 
                                    Emoji,
                                    TargetDays,
                                    StartDate,
                                    EndDate
                                    FROM Goals";

            using var reader = command.ExecuteReader();

            while (reader.Read()) 
            {
                var goal = new Goal
                {
                    Id = reader.GetInt32(0),
                    Name = reader.GetString(1),
                    Emoji = reader.GetString(2),
                    TargetDays = reader.GetInt32(3),
                    StartDate = DateTime.Parse(reader.GetString(4)),
                    EndDate = reader.IsDBNull(5) ? null : DateTime.Parse(reader.GetString(5)),  
                };

                goal.Days = LoadDays(connection, goal.Id);

                goals.Add(goal);
            }

            return goals;
        }

        /// <summary>
        /// Loads Days from the database.
        /// </summary>
        /// <param name="connection"></param>
        /// <param name="goalId"></param>
        /// <returns></returns>
        private List<DayItem> LoadDays(SqliteConnection connection, int goalId)
        {
            var days = new List<DayItem>();

            var command = connection.CreateCommand();

            command.CommandText = "SELECT HabitDate, IsDone FROM Days WHERE GoalId = @goalId ORDER BY HabitDate";

            command.Parameters.AddWithValue("@goalId", goalId);

            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                days.Add(new DayItem                   
                {
                    Date= DateTime.Parse(reader.GetString(0)),
                    IsDone = reader.GetInt32(1) == 1
                });
               
            }

            return days;
        }

        /// <summary>
        /// Updates completion status for a specific habit day.
        /// </summary>
        /// <param name="goalId"></param>
        /// <param name="date"></param>
        /// <param name="isDone"></param>
        public void UpdateDay(int goalId, DateTime date, bool isDone)
        {
            using var connection = new SqliteConnection(_connectionString);

            connection.Open();

            var command = connection.CreateCommand();

            command.CommandText = @"
                UPDATE Days 
                SET IsDone = @isDone 
                WHERE GoalId = @goalId 
                AND HabitDate = @habitDate";

            command.Parameters.AddWithValue("@isDone", isDone ? 1 : 0);
            command.Parameters.AddWithValue("@goalId", goalId);
            command.Parameters.AddWithValue("@habitDate", date.ToString("yyyy-MM-dd")); 

            command.ExecuteNonQuery();
        }

        /// <summary>
        /// Deletes a habit and all associated days.
        /// </summary>
        /// <param name="goalId"></param>
        public void DeleteGoal(int goalId)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            var deleteDays = connection.CreateCommand();
            deleteDays.CommandText =
                "DELETE FROM Days WHERE GoalId=@goalId";

            deleteDays.Parameters.AddWithValue("@goalId", goalId);
            deleteDays.ExecuteNonQuery();

            var deleteGoal = connection.CreateCommand();
            deleteGoal.CommandText =
                "DELETE FROM Goals WHERE Id=@goalId";

            deleteGoal.Parameters.AddWithValue("@goalId", goalId);
            deleteGoal.ExecuteNonQuery();
        }

        public void UpdateGoal(Goal goal)
        {
            using var connection = new SqliteConnection(_connectionString);

            connection.Open();

            var command = connection.CreateCommand();

            command.CommandText = @"
                UPDATE Goals 
                SET Name = @name, Emoji = @emoji, TargetDays = @targetDays, StartDate = @startDate, EndDate = @endDate 
                WHERE Id = @id";

            command.Parameters.AddWithValue("@name", goal.Name);
            command.Parameters.AddWithValue("@emoji", goal.Emoji);
            command.Parameters.AddWithValue("@targetDays", goal.TargetDays);
            command.Parameters.AddWithValue("@startDate", goal.StartDate.ToString("yyyy-MM-dd"));
            command.Parameters.AddWithValue("@endDate", goal.EndDate?.ToString("yyyy-MM-dd")    );
            command.Parameters.AddWithValue("@id", goal.Id);
            command.ExecuteNonQuery();
        }
    }

}
