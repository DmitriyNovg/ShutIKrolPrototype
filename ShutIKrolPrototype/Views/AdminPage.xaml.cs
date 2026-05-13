using System.Linq;
using System.Windows;
using System.Windows.Controls;
using ShutIKrolPrototype.Models;

namespace ShutIKrolPrototype.Views
{
    public partial class AdminPage : Page
    {
        public AdminPage()
        {
            InitializeComponent();
            LoadAllData();
        }

        private void LoadAllData()
        {
            using (var db = new ShutIKrolAppEntities())
            {
                ComplaintsGrid.ItemsSource = db.Complaints.ToList();

                AuthorAppsGrid.ItemsSource = db.AuthorApplications.ToList().Select(a => new
                {
                    a.ApplicationId,
                    UserName = db.Users.First(u => u.UserId == a.UserId).DisplayName,
                    a.MotivationText,
                    a.CreatedAt
                }).ToList();

                UnfreezeGrid.ItemsSource = db.UnfreezeApplications.ToList();

                UsersGrid.ItemsSource = db.Users.ToList().Select(u => new
                {
                    u.UserId,
                    u.Login,
                    u.DisplayName,
                    u.Email,
                    RoleName = db.Roles.First(r => r.RoleId == u.RoleId).RoleName,
                    u.IsFrozen
                }).ToList();
            }
        }

        private void AcceptComplaint_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && int.TryParse(btn.Tag.ToString(), out int id))
            {
                using (var db = new ShutIKrolAppEntities())
                {
                    var complaint = db.Complaints.Find(id);
                    if (complaint != null)
                    {
                        if (complaint.TargetBookId != null)
                        {
                            var book = db.Books.Find(complaint.TargetBookId);
                            if (book != null) book.IsFrozen = true;
                        }
                        if (complaint.TargetReviewId != null)
                        {
                            var review = db.Reviews.Find(complaint.TargetReviewId);
                            if (review != null) db.Reviews.Remove(review);
                        }
                        db.Complaints.Remove(complaint);
                        db.SaveChanges();
                    }
                }
                LoadAllData();
            }
        }

        private void RejectComplaint_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && int.TryParse(btn.Tag.ToString(), out int id))
            {
                using (var db = new ShutIKrolAppEntities())
                {
                    var c = db.Complaints.Find(id);
                    if (c != null) { db.Complaints.Remove(c); db.SaveChanges(); }
                }
                LoadAllData();
            }
        }

        private void AcceptAuthorApp_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && int.TryParse(btn.Tag.ToString(), out int appId))
            {
                using (var db = new ShutIKrolAppEntities())
                {
                    var app = db.AuthorApplications.Find(appId);
                    if (app != null)
                    {
                        var user = db.Users.Find(app.UserId);
                        if (user != null) user.RoleId = 2;
                        db.AuthorApplications.Remove(app);
                        db.SaveChanges();
                    }
                }
                LoadAllData();
            }
        }

        private void RejectAuthorApp_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && int.TryParse(btn.Tag.ToString(), out int appId))
            {
                using (var db = new ShutIKrolAppEntities())
                {
                    var app = db.AuthorApplications.Find(appId);
                    if (app != null) { db.AuthorApplications.Remove(app); db.SaveChanges(); }
                }
                LoadAllData();
            }
        }

        private void AcceptUnfreeze_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && int.TryParse(btn.Tag.ToString(), out int id))
            {
                using (var db = new ShutIKrolAppEntities())
                {
                    var app = db.UnfreezeApplications.Find(id);
                    if (app != null)
                    {
                        if (app.TargetBookId.HasValue)
                        {
                            var book = db.Books.Find(app.TargetBookId.Value);
                            if (book != null) book.IsFrozen = false;
                        }
                        else
                        {
                            var user = db.Users.Find(app.UserId);
                            if (user != null) user.IsFrozen = false;
                        }
                        db.UnfreezeApplications.Remove(app);
                        db.SaveChanges();
                    }
                }
                LoadAllData();
            }
        }

        private void RejectUnfreeze_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && int.TryParse(btn.Tag.ToString(), out int id))
            {
                using (var db = new ShutIKrolAppEntities())
                {
                    var app = db.UnfreezeApplications.Find(id);
                    if (app != null) { db.UnfreezeApplications.Remove(app); db.SaveChanges(); }
                }
                LoadAllData();
            }
        }

        private void SetRoleReader_Click(object sender, RoutedEventArgs e) => SetRole((Button)sender, 1);
        private void SetRoleAuthor_Click(object sender, RoutedEventArgs e) => SetRole((Button)sender, 2);
        private void SetRoleAdmin_Click(object sender, RoutedEventArgs e) => SetRole((Button)sender, 3);

        private void SetRole(Button btn, int roleId)
        {
            if (int.TryParse(btn.Tag.ToString(), out int userId))
            {
                using (var db = new ShutIKrolAppEntities())
                {
                    var user = db.Users.Find(userId);
                    if (user != null) { user.RoleId = roleId; db.SaveChanges(); }
                }
                LoadAllData();
            }
        }

        private void ChangePassword_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && int.TryParse(btn.Tag.ToString(), out int userId))
            {
                var parent = btn.Parent as StackPanel;
                if (parent != null)
                {
                    var passwordBox = parent.Children.OfType<TextBox>().FirstOrDefault();
                    if (passwordBox != null)
                    {
                        using (var db = new ShutIKrolAppEntities())
                        {
                            var user = db.Users.Find(userId);
                            if (user != null) { user.PasswordHash = passwordBox.Text; db.SaveChanges(); }
                        }
                        MessageBox.Show("Пароль изменён");
                        LoadAllData();
                    }
                }
            }
        }
    }
}