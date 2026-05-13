using System.Linq;
using System.Windows;
using System.Windows.Controls;
using ShutIKrolPrototype.Models;
using ShutIKrolPrototype.Services;

namespace ShutIKrolPrototype.Views
{
    public partial class ProfilePage : Page
    {
        public ProfilePage()
        {
            InitializeComponent();
            LoadProfile();
        }

        private void LoadProfile()
        {
            AuthService.RefreshUser();
            var user = AuthService.CurrentUser;
            if (user == null) return;

            TbDisplayName.Text = user.DisplayName;
            TbLogin.Text = "Логин: " + user.Login;
            TbEmail.Text = "Email: " + user.Email;

            using (var db = new ShutIKrolAppEntities())
            {
                var role = db.Roles.Find(user.RoleId);
                TbRole.Text = "Роль: " + role?.RoleName;

                if (role != null && role.RoleName == "Читатель")
                    BtnApplyAuthor.Visibility = Visibility.Visible;
                else
                    BtnApplyAuthor.Visibility = Visibility.Collapsed;

                if (user.IsFrozen)
                {
                    FrozenWarning.Visibility = Visibility.Visible;
                    var complaint = db.Complaints.FirstOrDefault(c => c.ComplainantUserId == user.UserId);
                    TbFrozenReason.Text = "Причина: " + (complaint?.Reason ?? "Не указана");
                }
                else
                {
                    FrozenWarning.Visibility = Visibility.Collapsed;
                }

                var reviews = db.Reviews.Where(r => r.UserId == user.UserId).ToList()
                    .Select(r => new
                    {
                        BookTitle = db.Books.First(b => b.BookId == r.BookId).Title,
                        r.Rating,
                        r.ReviewText
                    }).ToList();
                MyReviewsList.ItemsSource = reviews;
            }
        }

        private void BtnApplyAuthor_Click(object sender, RoutedEventArgs e)
        {
            using (var db = new ShutIKrolAppEntities())
            {
                if (db.AuthorApplications.Any(a => a.UserId == AuthService.CurrentUser.UserId))
                {
                    MessageBox.Show("Заявка уже подана");
                    return;
                }
                db.AuthorApplications.Add(new AuthorApplications
                {
                    UserId = AuthService.CurrentUser.UserId,
                    MotivationText = "Хочу стать автором и публиковать свои произведения",
                    CreatedAt = System.DateTime.Now
                });
                db.SaveChanges();
                MessageBox.Show("Заявка на роль Автора отправлена");
            }
        }

        private void BtnAppealFreeze_Click(object sender, RoutedEventArgs e)
        {
            using (var db = new ShutIKrolAppEntities())
            {
                if (db.UnfreezeApplications.Any(u => u.UserId == AuthService.CurrentUser.UserId && u.TargetBookId == null))
                {
                    MessageBox.Show("Заявка на разморозку уже подана");
                    return;
                }
                db.UnfreezeApplications.Add(new UnfreezeApplications
                {
                    UserId = AuthService.CurrentUser.UserId,
                    TargetBookId = null,
                    Justification = "Прошу разморозить мой аккаунт, так как заморозка была ошибочной",
                    CreatedAt = System.DateTime.Now
                });
                db.SaveChanges();
                MessageBox.Show("Заявка на разморозку аккаунта отправлена");
            }
        }
    }
}