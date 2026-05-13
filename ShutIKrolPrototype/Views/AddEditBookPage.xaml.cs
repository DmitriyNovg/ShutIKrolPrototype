using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using ShutIKrolPrototype.Models;
using ShutIKrolPrototype.Services;

namespace ShutIKrolPrototype.Views
{
    public partial class AddEditBookPage : Page
    {
        private int? _editBookId;

        public AddEditBookPage(int? bookId = null)
        {
            InitializeComponent();
            _editBookId = bookId;
            LoadGenres();

            if (bookId.HasValue)
            {
                PageTitle.Text = "Редактировать книгу";
                LoadBookData(bookId.Value);
            }
        }

        private void LoadGenres()
        {
            using (var db = new ShutIKrolAppEntities())
            {
                var genres = db.Genres.ToList();
                GenresCheckList.ItemsSource = genres;
                GenresCheckList.DisplayMemberPath = "Name";
            }
        }

        private void LoadBookData(int bookId)
        {
            using (var db = new ShutIKrolAppEntities())
            {
                var book = db.Books.Find(bookId);
                if (book != null)
                {
                    TitleBox.Text = book.Title;
                    DescBox.Text = book.Description;
                    TextContentBox.Text = book.TextContent;

                    var selectedIds = db.Database
                        .SqlQuery<int>("SELECT GenreId FROM BookGenres WHERE BookId = @p0", bookId)
                        .ToList();

                    foreach (Genres genre in GenresCheckList.Items)
                    {
                        if (selectedIds.Contains(genre.GenreId))
                            GenresCheckList.SelectedItems.Add(genre);
                    }
                }
            }
        }

        private void SaveBook_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TitleBox.Text) || string.IsNullOrWhiteSpace(TextContentBox.Text))
            {
                StatusText.Text = "Заполните название и текст";
                StatusText.Foreground = Brushes.Red;
                return;
            }

            var selectedGenres = GenresCheckList.SelectedItems.Cast<Genres>().ToList();
            if (!selectedGenres.Any())
            {
                StatusText.Text = "Выберите хотя бы один жанр";
                StatusText.Foreground = Brushes.Red;
                return;
            }

            using (var db = new ShutIKrolAppEntities())
            {
                Books book;
                if (_editBookId.HasValue)
                {
                    book = db.Books.Find(_editBookId.Value);
                    book.Title = TitleBox.Text;
                    book.Description = DescBox.Text;
                    book.TextContent = TextContentBox.Text;

                    db.Database.ExecuteSqlCommand("DELETE FROM BookGenres WHERE BookId = @p0", book.BookId);
                }
                else
                {
                    book = new Books
                    {
                        Title = TitleBox.Text,
                        Description = DescBox.Text,
                        TextContent = TextContentBox.Text,
                        AuthorId = AuthService.CurrentUser.UserId,
                        PublicationDate = DateTime.Now,
                        IsFrozen = false
                    };
                    db.Books.Add(book);
                }

                db.SaveChanges();

                foreach (var g in selectedGenres)
                {
                    db.Database.ExecuteSqlCommand(
                        "INSERT INTO BookGenres (BookId, GenreId) VALUES (@p0, @p1)",
                        book.BookId, g.GenreId);
                }

                StatusText.Text = "Сохранено!";
                StatusText.Foreground = Brushes.LightGreen;
            }
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            (Window.GetWindow(this) as MainWindow)?.MainFrame.Navigate(new AuthorPage());
        }
    }
}