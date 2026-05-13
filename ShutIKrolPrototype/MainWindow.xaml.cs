using System.Windows;
using ShutIKrolPrototype.Models;
using ShutIKrolPrototype.Services;
using ShutIKrolPrototype.Views;

namespace ShutIKrolPrototype
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            UpdateSidebarVisibility();
            MainFrame.Navigate(new CatalogPage());
        }

        private void UpdateSidebarVisibility()
        {
            var user = AuthService.CurrentUser;
            if (user == null) return;

            using (var db = new ShutIKrolAppEntities())
            {
                var role = db.Roles.Find(user.RoleId);
                BtnAdmin.Visibility = (role != null && role.RoleName == "Администратор")
                    ? Visibility.Visible : Visibility.Collapsed;
                BtnAuthor.Visibility = (role != null && role.RoleName == "Автор")
                    ? Visibility.Visible : Visibility.Collapsed;
            }

            BtnFrozenWarn.Visibility = user.IsFrozen ? Visibility.Visible : Visibility.Collapsed;
        }

        private void BtnCatalog_Click(object sender, RoutedEventArgs e)
            => MainFrame.Navigate(new CatalogPage());
        private void BtnLists_Click(object sender, RoutedEventArgs e)
            => MainFrame.Navigate(new ReadingListsPage());
        private void BtnAdmin_Click(object sender, RoutedEventArgs e)
            => MainFrame.Navigate(new AdminPage());
        private void BtnAuthor_Click(object sender, RoutedEventArgs e)
            => MainFrame.Navigate(new AuthorPage());
        private void BtnProfile_Click(object sender, RoutedEventArgs e)
            => MainFrame.Navigate(new ProfilePage());
        private void BtnFrozenWarn_Click(object sender, RoutedEventArgs e)
            => MainFrame.Navigate(new ProfilePage());
        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
            => Application.Current.Shutdown();
    }
}