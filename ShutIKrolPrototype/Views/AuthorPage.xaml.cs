using System.Linq;
using System.Windows;
using System.Windows.Controls;
using ShutIKrolPrototype.Models;
using ShutIKrolPrototype.Services;

namespace ShutIKrolPrototype.Views
{
    public partial class AuthorPage : Page
    {
        public AuthorPage()
        {
            InitializeComponent();
            LoadBooks();
        }

        private void LoadBooks()
        {
            using (var db = new ShutIKrolAppEntities())
            {
                var userId = AuthService.CurrentUser.UserId;
                var books = db.Books.Where(b => b.AuthorId == userId).ToList().Select(b =>
                {
                    var genreIds = db.Database
                        .SqlQuery<int>("SELECT GenreId FROM BookGenres WHERE BookId = @p0", b.BookId)
                        .ToList();
                    var genreNames = db.Genres
                        .Where(g => genreIds.Contains(g.GenreId))
                        .Select(g => g.Name)
                        .ToList();

                    return new
                    {
                        BookId = b.BookId,
                        Title = b.Title,
                        StatusText = b.IsFrozen ? "Заморожена" : "Активна",
                        IsFrozen = b.IsFrozen,
                        GenresStr = string.Join(", ", genreNames)
                    };
                }).ToList();

                AuthorBooksList.ItemsSource = books;
            }
        }

        private void BtnAddBook_Click(object sender, RoutedEventArgs e)
        {
            (Window.GetWindow(this) as MainWindow)?.MainFrame.Navigate(new AddEditBookPage());
        }

        private void BtnRefresh_Click(object sender, RoutedEventArgs e) => LoadBooks();

        private void EditBook_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is int id)
                (Window.GetWindow(this) as MainWindow)?.MainFrame.Navigate(new AddEditBookPage(id));
        }

        private void AppealBookFreeze_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is int bookId)
            {
                using (var db = new ShutIKrolAppEntities())
                {
                    if (db.UnfreezeApplications.Any(u =>
                        u.UserId == AuthService.CurrentUser.UserId && u.TargetBookId == bookId))
                    {
                        MessageBox.Show("Заявка на разморозку этой книги уже подана");
                        return;
                    }
                    db.UnfreezeApplications.Add(new UnfreezeApplications
                    {
                        UserId = AuthService.CurrentUser.UserId,
                        TargetBookId = bookId,
                        Justification = "Прошу разморозить книгу, она не нарушает правил",
                        CreatedAt = System.DateTime.Now
                    });
                    db.SaveChanges();
                    MessageBox.Show("Заявка на разморозку книги отправлена");
                }
            }
        }
    }
}