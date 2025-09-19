using System;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;

namespace ModernWPFApp
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            InitializeData();
        }

        private void InitializeData()
        {
            // Initialize sample data for the DataGrid
            var users = new ObservableCollection<User>
            {
                new User { Name = "John Doe", Email = "john.doe@example.com", Status = "Active", LastLogin = "2024-01-15 10:30" },
                new User { Name = "Jane Smith", Email = "jane.smith@example.com", Status = "Active", LastLogin = "2024-01-15 09:15" },
                new User { Name = "Bob Johnson", Email = "bob.johnson@example.com", Status = "Inactive", LastLogin = "2024-01-14 16:45" },
                new User { Name = "Alice Brown", Email = "alice.brown@example.com", Status = "Active", LastLogin = "2024-01-15 11:20" },
                new User { Name = "Charlie Wilson", Email = "charlie.wilson@example.com", Status = "Pending", LastLogin = "2024-01-15 08:00" }
            };

            UsersDataGrid.ItemsSource = users;
        }

        private void NavigationList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (NavigationList.SelectedItem is ListBoxItem selectedItem)
            {
                string tag = selectedItem.Tag?.ToString();
                
                // Hide all content areas
                DashboardContent.Visibility = Visibility.Collapsed;
                UsersContent.Visibility = Visibility.Collapsed;
                AnalyticsContent.Visibility = Visibility.Collapsed;
                SettingsContent.Visibility = Visibility.Collapsed;

                // Show selected content area
                switch (tag)
                {
                    case "Dashboard":
                        DashboardContent.Visibility = Visibility.Visible;
                        break;
                    case "Users":
                        UsersContent.Visibility = Visibility.Visible;
                        break;
                    case "Analytics":
                        AnalyticsContent.Visibility = Visibility.Visible;
                        break;
                    case "Settings":
                        SettingsContent.Visibility = Visibility.Visible;
                        break;
                }
            }
        }
    }

    public class User
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string Status { get; set; }
        public string LastLogin { get; set; }
    }
}
