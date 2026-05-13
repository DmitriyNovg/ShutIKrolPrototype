using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using ShutIKrolPrototype.Models;
using ShutIKrolPrototype.Services;

namespace ShutIKrolPrototype.Views
{
    public partial class CatalogPage : Page
    {
        private List<BookDisplay> _allBooks = new List<BookDisplay>();

        public CatalogPage()
        {
            InitializeComponent();
            LoadGenres();
            LoadBooks();
        }

        private void LoadGenres()
        {
            try
            {
                using (var db = new ShutIKrolAppEntities())
                {
                    var genres = db.Genres.ToList();
                    genres.Insert(0, new Genres { GenreId = 0, Name = "Все жанры" });
                    GenreFilter.ItemsSource = genres;
                    GenreFilter.DisplayMemberPath = "Name";
                    GenreFilter.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки жанров: " + ex.Message);
            }
        }

        private void LoadBooks()
        {
            try
            {
                using (var db = new ShutIKrolAppEntities())
                {
                    var booksData = db.Books
                        .Where(b => !b.IsFrozen)
                        .ToList();

                    _allBooks = booksData.Select(b =>
                    {
                        // Получаем ID жанров через прямой SQL
                        List<int> genreIds;
                        try
                        {
                            genreIds = db.Database
                                .SqlQuery<int>("SELECT GenreId FROM BookGenres WHERE BookId = @p0", b.BookId)
                                .ToList();
                        }
                        catch
                        {
                            genreIds = new List<int>();
                        }

                        // Получаем названия жанров
                        List<string> genreNames;
                        try
                        {
                            genreNames = db.Genres
                                .Where(g => genreIds.Contains(g.GenreId))
                                .Select(g => g.Name)
                                .ToList();
                        }
                        catch
                        {
                            genreNames = new List<string>();
                        }

                        // Получаем имя автора
                        string authorName;
                        try
                        {
                            authorName = db.Users
                                .Where(u => u.UserId == b.AuthorId)
                                .Select(u => u.DisplayName)
                                .FirstOrDefault();
                        }
                        catch
                        {
                            authorName = "Неизвестный автор";
                        }

                        // Получаем средний рейтинг
                        double avgRating;
                        try
                        {
                            var reviews = db.Reviews.Where(r => r.BookId == b.BookId);
                            avgRating = reviews.Any() ? reviews.Average(r => r.Rating) : 0;
                        }
                        catch
                        {
                            avgRating = 0;
                        }

                        return new BookDisplay
                        {
                            BookId = b.BookId,
                            Title = b.Title ?? "Без названия",
                            AuthorName = authorName,
                            AvgRating = avgRating,
                            GenresStr = string.Join(", ", genreNames)
                        };
                    }).ToList();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки книг: " + ex.Message);
                _allBooks = new List<BookDisplay>();
            }

            ApplyFilters();
        }

        private void ApplyFilters()
        {
            if (_allBooks == null)
                _allBooks = new List<BookDisplay>();

            var filtered = _allBooks.AsEnumerable();

            // Поиск
            if (!string.IsNullOrWhiteSpace(SearchBox?.Text))
            {
                var s = SearchBox.Text.ToLower();
                filtered = filtered.Where(b =>
                    (b.Title != null && b.Title.ToLower().Contains(s)) ||
                    (b.AuthorName != null && b.AuthorName.ToLower().Contains(s)));
            }

            // Фильтр по жанру
            if (GenreFilter?.SelectedItem is Genres g && g.GenreId != 0)
            {
                filtered = filtered.Where(b =>
                    b.GenresStr != null && b.GenresStr.Contains(g.Name));
            }

            // Сортировка
            if (SortCombo?.SelectedItem is ComboBoxItem item &&
                item.Tag != null &&
                item.Tag.ToString() == "rating")
            {
                filtered = filtered.OrderByDescending(b => b.AvgRating);
            }
            else
            {
                filtered = filtered.OrderBy(b => b.Title ?? string.Empty);
            }

            // Привязка к ListBox
            if (BooksListBox != null)
            {
                BooksListBox.ItemsSource = filtered.ToList();
            }
        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e) => ApplyFilters();
        private void SortCombo_SelectionChanged(object sender, SelectionChangedEventArgs e) => ApplyFilters();
        private void GenreFilter_SelectionChanged(object sender, SelectionChangedEventArgs e) => ApplyFilters();

        private void OpenBook_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is int id)
                (Window.GetWindow(this) as MainWindow)?.MainFrame.Navigate(new BookPage(id));
        }

        private void AddToList_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is int bookId)
            {
                var win = new AddToListWindow();
                if (win.ShowDialog() == true)
                {
                    try
                    {
                        using (var db = new ShutIKrolAppEntities())
                        {
                            var existing = db.ReadingLists.FirstOrDefault(rl =>
                                rl.UserId == AuthService.CurrentUser.UserId && rl.BookId == bookId);
                            if (existing != null)
                                existing.StatusId = win.SelectedStatusId;
                            else
                                db.ReadingLists.Add(new ReadingLists
                                {
                                    UserId = AuthService.CurrentUser.UserId,
                                    BookId = bookId,
                                    StatusId = win.SelectedStatusId,
                                    AddedDate = DateTime.Now
                                });
                            db.SaveChanges();
                        }
                        MessageBox.Show("Книга добавлена в список");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ошибка: " + ex.Message);
                    }
                }
            }
        }
    }

    public class BookDisplay
    {
        public int BookId { get; set; }
        public string Title { get; set; }
        public string AuthorName { get; set; }
        public double AvgRating { get; set; }
        public string GenresStr { get; set; }
    }
}