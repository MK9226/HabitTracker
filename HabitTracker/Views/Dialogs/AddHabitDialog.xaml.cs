using HabitTracker.Helpers;
using System;
using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace HabitTracker.Views.Dialogs
{
    /// <summary>
    /// Interaction logic for AddHabitDialog.xaml
    /// </summary>
    public partial class AddHabitDialog : Window
    {
        public string HabitName { get; private set; } = string.Empty;
        public string HabitEmoji { get; private set; } = string.Empty;
        public int TargetDays { get; private set; } = 30;

        public AddHabitDialog()
        {
            InitializeComponent();

            DaysTextBox.Text = "30";
        }

        private void EmojiBox_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            EmojiTextBox.Focus();

            EmojiHelper.OpenEmojiPanel();

            e.Handled = true;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if(string.IsNullOrWhiteSpace(NameTextBox.Text))
            {
                MessageBox.Show(
                    "Please enter a habit name.",
                    "Validation Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning
                    );

                return;
            }
            
            if(!int.TryParse(DaysTextBox.Text, out int days))
            {
                MessageBox.Show(
                    "Duration must be a number",
                    "Validation Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning
                    );

                return; 
            }

            if(days < 1)
            {
                MessageBox.Show(
                    "Duration must be at least 1 day.",
                    "Validation Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning
                    );

                return;
            }

            HabitName = NameTextBox.Text.Trim();

            HabitEmoji = EmojiTextBox.Text.Trim();

            TargetDays = days;

            DialogResult = true;
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}
