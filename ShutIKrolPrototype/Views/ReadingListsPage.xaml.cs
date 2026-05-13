using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using ShutIKrolPrototype.Models;
using ShutIKrolPrototype.Services;

namespace ShutIKrolPrototype.Views
{
    public partial class ReadingListsPage : Page
    {
        private int _currentStatusId = 3;
        private List<BookDisplay> _allListBooks = new List<BookDisplay>();

        public ReadingListsPage()
        {
            InitializeComponent();
            LoadGenres();
            HighlightActiveButton();
            LoadBooksForStatus();
        }

        private void LoadGenres()
        {
            try
            {
                using (var db = new ShutIKrolAppEntities())
                {
                    var genres = db.Genres.ToList();
                    genres.Insert(0, new Genres { GenreId = 0, Name = "Все жанры" });

                    if (GenreRL != null)
                    {
                        GenreRL.ItemsSource = genres;
                        GenreRL.DisplayMemberPath = "Name";
                        GenreRL.SelectedIndex = 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки жанров: " + ex.Message);
            }
        }

        private void SwitchList_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && int.TryParse(btn.Tag.ToString(), out int statusId))
            {
                _currentStatusId = statusId;
                HighlightActiveButton();
                LoadBooksForStatus();
            }
        }

        private void HighlightActiveButton()
        {
            var activeColor = new SolidColorBrush(Color.FromRgb(0, 122, 204));
            var inactiveColor = new SolidColorBrush(Color.FromRgb(85, 85, 85));

            if (BtnAbandoned != null) BtnAbandoned.Background = _currentStatusId == 1 ? activeColor : inactiveColor;
            if (BtnPlanned != null) BtnPlanned.Background = _currentStatusId == 2 ? activeColor : inactiveColor;
            if (BtnReading != null) BtnReading.Background = _currentStatusId == 3 ? activeColor : inactiveColor;
            if (BtnRead != null) BtnRead.Background = _currentStatusId == 4 ? activeColor : inactiveColor;
        }

        private void LoadBooksForStatus()
        {
            try
            {
                using (var db = new ShutIKrolAppEntities())
                {
                    var userId = AuthService.CurrentUser.UserId;

                    var readingListData = db.ReadingLists
                        .Where(rl => rl.UserId == userId && rl.StatusId == _currentStatusId)
                        .ToList();

                    _allListBooks = readingListData.Select(rl =>
                    {
                        var book = db.Books.Find(rl.BookId);
                        if (book == null) return null;

                        List<int> genreIds;
                        try
                        {
                            genreIds = db.Database
                                .SqlQuery<int>("SELECT GenreId FROM BookGenres WHERE BookId = @p0", book.BookId)
                                .ToList();
                        }
                        catch
                        {
                            genreIds = new List<int>();
                        }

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

                        string authorName;
                        try
                        {
                            authorName = db.Users
                                .Where(u => u.UserId == book.AuthorId)
                                .Select(u => u.DisplayName)
                                .FirstOrDefault();
                        }
                        catch
                        {
                            authorName = "Неизвестный автор";
                        }

                        double avgRating;
                        try
                        {
                            var reviews = db.Reviews.Where(r => r.BookId == book.BookId);
                            avgRating = reviews.Any() ? reviews.Average(r => r.Rating) : 0;
                        }
                        catch
                        {
                            avgRating = 0;
                        }

                        return new BookDisplay
                        {
                            BookId = book.BookId,
                            Title = book.Title ?? "Без названия",
                            AuthorName = authorName,
                            AvgRating = avgRating,
                            GenresStr = string.Join(", ", genreNames)
                        };
                    }).Where(b => b != null).ToList();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки списка книг: " + ex.Message);
                _allListBooks = new List<BookDisplay>();
            }

            ApplyFiltersToList();
        }

        private void ApplyFiltersToList()
        {
            if (_allListBooks == null)
                _allListBooks = new List<BookDisplay>();

            var filtered = _allListBooks.AsEnumerable();

            // Поиск
            if (!string.IsNullOrWhiteSpace(SearchRL?.Text))
            {
                var s = SearchRL.Text.ToLower();
                filtered = filtered.Where(b =>
                    (b.Title != null && b.Title.ToLower().Contains(s)) ||
                    (b.AuthorName != null && b.AuthorName.ToLower().Contains(s)));
            }

            // Фильтр по жанру
            if (GenreRL?.SelectedItem is Genres g && g.GenreId != 0)
            {
                filtered = filtered.Where(b =>
                    b.GenresStr != null && b.GenresStr.Contains(g.Name));
            }

            // Сортировка
            if (SortRL?.SelectedItem is ComboBoxItem item &&
                item.Tag != null &&
                item.Tag.ToString() == "rating")
            {
                filtered = filtered.OrderByDescending(b => b.AvgRating);
            }
            else
            {
                filtered = filtered.OrderBy(b => b.Title ?? string.Empty);
            }

            // Привязка
            if (ReadingListBox != null)
            {
                ReadingListBox.ItemsSource = filtered.ToList();
            }
        }

        private void SearchRL_TextChanged(object sender, TextChangedEventArgs e) => ApplyFiltersToList();
        private void SortRL_SelectionChanged(object sender, SelectionChangedEventArgs e) => ApplyFiltersToList();
        private void GenreRL_SelectionChanged(object sender, SelectionChangedEventArgs e) => ApplyFiltersToList();

        private void OpenBookRL_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is int id)
                (Window.GetWindow(this) as MainWindow)?.MainFrame.Navigate(new BookPage(id));
        }

        private void MoveBook_Click(object sender, RoutedEventArgs e)
        {
            if (ReadingListBox?.SelectedItem is BookDisplay selected)
            {
                var win = new MoveBookWindow();
                if (win.ShowDialog() == true)
                {
                    try
                    {
                        using (var db = new ShutIKrolAppEntities())
                        {
                            var entry = db.ReadingLists.FirstOrDefault(rl =>
                                rl.UserId == AuthService.CurrentUser.UserId && rl.BookId == selected.BookId);
                            if (entry != null)
                            {
                                entry.StatusId = win.SelectedStatusId;
                                db.SaveChanges();
                            }
                        }
                        LoadBooksForStatus();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ошибка перемещения: " + ex.Message);
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите книгу для перемещения");
            }
        }
    }
}