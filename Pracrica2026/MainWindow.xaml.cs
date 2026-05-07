using System.Windows;
using System.Windows.Controls;

namespace LibraryDesk
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            // Încarcă Dashboard la start
            MainContent.Navigate(new DashboardPage());
        }

        private void Dashboard_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Navigate(new DashboardPage());
        }

        private void Books_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Navigate(new BooksPage());
        }

        private void Users_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Navigate(new UsersPage());
        }
    }
}

