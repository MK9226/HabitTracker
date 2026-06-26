# Habit Tracker

A desktop Habit Tracker application built with C#, WPF, MVVM and SQLite.

This application helps users build positive habits by tracking daily progress, 
monitoring streaks, and visualizing completion rates over a custom time period.

## Features

### Habit Management

- Create habits with custom name and emoji
- Set a habit duration (e.g. 7 days, 30 days, 90 days, etc.)
- Edit existing habits
- Delete habits
- Save habits permanently using SQLite

### Daily Tracking

- Mark habits as completed using a checkbox
- Completion status is saved automatically
- Progress persists after application restart

### Date-Based Tracking

- Habits are visible only within their active date range
- Example: 
      - Start Date: 26.06.2026
	  - Duration : 30 days
	  - End Date: 25.07.2026
- Future habits days can be viewed in advance
- Past dates before the habit start date are hidden

### Progress Tracking

- Progress bar for each habit
- Completion percentage calculation
- Current streak tracking
- Remaining days calculation

### Statistics Dashboard

- Total Habits
- Completed Days
- Overall Progress
- Completed Habits
- Average Progress
- Best Streak

### Settings Page

- Application settings screen
- Ready for future enhancements

## Technologies

- C#
- WPF(.NET)
- MVVM Architecture
- SQLite
- XAML
- Data Binding
- ICommand
- ObservableCollection


## Project Structure

HabitTracker
│
├── Helpers
│   ├── BaseViewModel.cs
│   └── RelayCommand.cs
│
├── Models
│   ├── Goal.cs
│   ├── DayItem.cs
│   └── WeekDayModel.cs
│
├── Services
│   └── DatabaseService.cs
│
├── ViewModels
│   ├── MainViewModel.cs
│   └── GoalItemViewModel.cs
│
├── Views
│   ├── UserControls
│   └── Dialogs
│
└── Data
    └── SQLite Database


## How to Run

### Prerequisites

- Visual Studio 2022
- .NET Desktop Development workload
- .NET 8 (or your project target version)

### Installation

1. Clone the repository 
  git clone https://github.com/MK9226/HabitTracker.git
2. Open the solution in Visual Studio
3. Restore NuGet packages
4. Run the application



