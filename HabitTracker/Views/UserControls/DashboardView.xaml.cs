using System.Windows.Controls;
using HabitTracker.ViewModels; 


namespace HabitTracker.Views.UserControls
{
    /// <summary>
    /// Interaction logic for DashboardView.xaml
    /// </summary>
    public partial class DashboardView : UserControl
    {
        public DashboardView()
        {
            InitializeComponent();

            DataContext = ((MainWindow)App.Current.MainWindow).DataContext;
        }
    }
}
