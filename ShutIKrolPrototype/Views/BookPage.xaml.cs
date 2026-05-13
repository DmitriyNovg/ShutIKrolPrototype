using System.Linq;
using System.Windows;
using System.Windows.Controls;
using ShutIKrolPrototype.Models;
using ShutIKrolPrototype.Services;

namespace ShutIKrolPrototype.Views
{
    public partial class BookPage : Page
    {
        private readonly int _bookId;

        public BookPage(int bookId)
        {
            InitializeComponent();
            _bookId = bookId;
            LoadBook();

            if (AuthService.CurrentUser == null) return;

            using (var db = new ShutIKrolAppEntities())
            {
                var role = db.Roles.Find(AuthService.CurrentUser.RoleId);
                if (role != null && role.RoleName == "Администратор")
                    BtnFreezeBook.Visibility = Visibility.Visible;
            }
        }

        private void LoadBook()
        {
            using (var db = new ShutIKrolAppEntities())
            {
                var book = db.Books.Find(_bookId);
                if (book == null) return;

                TbTitle.Text = book.Title;
                TbAuthor.Text = db.Users.Where(u => u.UserId == book.AuthorId)
                    .Select(u => u.DisplayName).FirstOrDefault();
                TbDescription.Text = book.Description;
                TbText.Text = book.TextContent;

                var ratings = db.Reviews.Where(r => r.BookId == _bookId).ToList();
                TbRating.Text = ratings.Any()
                    ? $"★ {ratings.Average(r => r.Rating):N1} ({ratings.Count} отзывов)"
                    : "Нет оценок";

                var genreIds = db.Database
                    .SqlQuery<int>("SELECT GenreId FROM BookGenres WHERE BookId = @p0", _bookId)
                    .ToList();
                var genreNames = db.Genres
                    .Where(g => genreIds.Contains(g.GenreId))
                    .Select(g => g.Name)
                    .ToList();
                TbGenres.Text = string.Join(", ", genreNames);

                var reviews = db.Reviews.Where(r => r.BookId == _bookId).ToList()
                    .Select(r => new ReviewDisplay
                    {
                        ReviewId = r.ReviewId,
                        UserName = db.Users.First(u => u.UserId == r.UserId).DisplayName,
                        Rating = r.Rating,
                        ReviewText = r.ReviewText,
                        CreatedAt = r.CreatedAt
                    }).ToList();
                ReviewsList.ItemsSource = reviews;
            }
        }

        private void SendReview_Click(object sender, RoutedEventArgs e)
        {
            if (AuthService.CurrentUser == null)
            {
                MessageBox.Show("Войдите в систему");
                return;
            }

            using (var db = new ShutIKrolAppEntities())
            {
                if (db.Reviews.Any(r => r.BookId == _bookId && r.UserId == AuthService.CurrentUser.UserId))
                {
                    MessageBox.Show("Вы уже оставили отзыв на эту книгу");
                    return;
                }

                var ratingText = (RatingCombo.SelectedItem as ComboBoxItem)?.Content.ToString();
                if (ratingText == null || !int.TryParse(ratingText, out int rating))
                    return;

                db.Reviews.Add(new Reviews
                {
                    BookId = _bookId,
                    UserId = AuthService.CurrentUser.UserId,
                    Rating = rating,
                    ReviewText = ReviewTextBox.Text,
                    CreatedAt = System.DateTime.Now
                });
                db.SaveChanges();
                ReviewTextBox.Clear();
                LoadBook();
            }
        }

        private void BtnComplainBook_Click(object sender, RoutedEventArgs e)
        {
            using (var db = new ShutIKrolAppEntities())
            {
                db.Complaints.Add(new Complaints
                {
                    ComplainantUserId = AuthService.CurrentUser.UserId,
                    TargetBookId = _bookId,
                    Reason = "Жалоба на книгу: " + TbTitle.Text,
                    CreatedAt = System.DateTime.Now
                });
                db.SaveChanges();
            }
            MessageBox.Show("Жалоба на книгу отправлена");
        }

        private void BtnComplainAuthor_Click(object sender, RoutedEventArgs e)
        {
            using (var db = new ShutIKrolAppEntities())
            {
                db.Complaints.Add(new Complaints
                {
                    ComplainantUserId = AuthService.CurrentUser.UserId,
                    TargetBookId = _bookId,
                    Reason = "Жалоба на автора книги: " + TbTitle.Text,
                    CreatedAt = System.DateTime.Now
                });
                db.SaveChanges();
            }
            MessageBox.Show("Жалоба на автора отправлена");
        }

        private void ComplainReview_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is int reviewId)
            {
                using (var db = new ShutIKrolAppEntities())
                {
                    db.Complaints.Add(new Complaints
                    {
                        ComplainantUserId = AuthService.CurrentUser.UserId,
                        TargetReviewId = reviewId,
                        Reason = "Жалоба на отзыв",
                        CreatedAt = System.DateTime.Now
                    });
                    db.SaveChanges();
                }
                MessageBox.Show("Жалоба на отзыв отправлена");
            }
        }

        private void BtnFreezeBook_Click(object sender, RoutedEventArgs e)
        {
            using (var db = new ShutIKrolAppEntities())
            {
                var book = db.Books.Find(_bookId);
                if (book != null)
                {
                    book.IsFrozen = true;
                    db.SaveChanges();
                }
            }
            MessageBox.Show("Книга заморожена");
        }
    }

    public class ReviewDisplay
    {
        public int ReviewId { get; set; }
        public string UserName { get; set; }
        public int Rating { get; set; }
        public string ReviewText { get; set; }
        public System.DateTime CreatedAt { get; set; }
    }
}