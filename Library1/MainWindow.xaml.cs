using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Microsoft.EntityFrameworkCore;
using LibraryManagement.Data;
using LibraryManagement.Models;
using LibraryManagement.Views;

namespace LibraryManagement
{
    public partial class MainWindow : Window
    {
        private LibraryContext _context;

        public MainWindow()
        {
            InitializeComponent();
            _context = new LibraryContext();
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                var authors = _context.Authors.ToList();
                authors.Insert(0, new Author { Id = 0, FirstName = "Все", LastName = "" });
                AuthorFilterComboBox.ItemsSource = authors;
                AuthorFilterComboBox.SelectedIndex = 0;

                var genres = _context.Genres.ToList();
                genres.Insert(0, new Genre { Id = 0, Name = "Все жанры" });
                GenreFilterComboBox.ItemsSource = genres;
                GenreFilterComboBox.SelectedIndex = 0;

                LoadBooks();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}");
            }
        }

        private void LoadBooks()
        {
            try
            {
                var query = _context.Books
                    .Include(b => b.BookAuthors)
                        .ThenInclude(ba => ba.Author)
                    .Include(b => b.BookGenres)
                        .ThenInclude(bg => bg.Genre)
                    .AsQueryable();

                if (!string.IsNullOrWhiteSpace(SearchTextBox?.Text))
                {
                    string search = SearchTextBox.Text.ToLower();
                    query = query.Where(b => b.Title.ToLower().Contains(search));
                }

                if (AuthorFilterComboBox?.SelectedValue != null && (int)AuthorFilterComboBox.SelectedValue != 0)
                {
                    int authorId = (int)AuthorFilterComboBox.SelectedValue;
                    query = query.Where(b => b.BookAuthors.Any(ba => ba.AuthorId == authorId));
                }

                if (GenreFilterComboBox?.SelectedValue != null && (int)GenreFilterComboBox.SelectedValue != 0)
                {
                    int genreId = (int)GenreFilterComboBox.SelectedValue;
                    query = query.Where(b => b.BookGenres.Any(bg => bg.GenreId == genreId));
                }

                var books = query.ToList();

                var bookViewModels = books.Select(b => new
                {
                    b.Id,
                    b.Title,
                    Authors = string.Join(", ", b.BookAuthors.Select(ba => ba.Author.FullName)),
                    Genres = string.Join(", ", b.BookGenres.Select(bg => bg.Genre.Name)),
                    b.PublishYear,
                    b.ISBN,
                    b.QuantityInStock
                }).ToList();

                BooksDataGrid.ItemsSource = bookViewModels;

                int totalBooks = books.Sum(b => b.QuantityInStock);
                TotalBooksTextBlock.Text = $"Всего книг в наличии: {totalBooks}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки книг: {ex.Message}");
            }
        }

        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            LoadBooks();
        }

        private void AuthorFilterComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            LoadBooks();
        }

        private void GenreFilterComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            LoadBooks();
        }

        private void ResetFilters_Click(object sender, RoutedEventArgs e)
        {
            SearchTextBox.Text = "";
            AuthorFilterComboBox.SelectedIndex = 0;
            GenreFilterComboBox.SelectedIndex = 0;
            LoadBooks();
        }

        private void AddBook_Click(object sender, RoutedEventArgs e)
        {
            var window = new BookWindow(_context);
            window.Owner = this;
            if (window.ShowDialog() == true)
            {
                LoadBooks();
                StatusTextBlock.Text = "Книга добавлена";
            }
        }

        private void EditBook_Click(object sender, RoutedEventArgs e)
        {
            if (BooksDataGrid.SelectedItem == null)
            {
                MessageBox.Show("Выберите книгу для редактирования");
                return;
            }

            dynamic selected = BooksDataGrid.SelectedItem;
            int bookId = selected.Id;
            var book = _context.Books
                .Include(b => b.BookAuthors)
                .Include(b => b.BookGenres)
                .FirstOrDefault(b => b.Id == bookId);

            if (book == null) return;

            var window = new BookWindow(_context, book);
            window.Owner = this;
            if (window.ShowDialog() == true)
            {
                LoadBooks();
                StatusTextBlock.Text = "Книга обновлена";
            }
        }

        private void DeleteBook_Click(object sender, RoutedEventArgs e)
        {
            if (BooksDataGrid.SelectedItem == null)
            {
                MessageBox.Show("Выберите книгу для удаления");
                return;
            }

            dynamic selected = BooksDataGrid.SelectedItem;
            int bookId = selected.Id;
            var book = _context.Books.Find(bookId);

            if (book == null) return;

            var result = MessageBox.Show($"Удалить книгу '{selected.Title}'?",
                "Подтверждение", MessageBoxButton.YesNo);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    _context.Books.Remove(book);
                    _context.SaveChanges();
                    LoadBooks();
                    StatusTextBlock.Text = "Книга удалена";
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка удаления: {ex.Message}");
                }
            }
        }

        private void ManageAuthors_Click(object sender, RoutedEventArgs e)
        {
            var window = new AuthorsWindow(_context);
            window.Owner = this;
            window.ShowDialog();
            LoadData();
        }

        private void ManageGenres_Click(object sender, RoutedEventArgs e)
        {
            var window = new GenresWindow(_context);
            window.Owner = this;
            window.ShowDialog();
            LoadData();
        }

        protected override void OnClosed(EventArgs e)
        {
            _context?.Dispose();
            base.OnClosed(e);
        }
    }
}