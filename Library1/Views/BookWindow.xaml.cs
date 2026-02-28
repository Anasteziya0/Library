using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using LibraryManagement.Data;
using LibraryManagement.Models;

namespace LibraryManagement.Views
{
    public partial class BookWindow : Window
    {
        private LibraryContext _context;
        private Book _book;
        private ObservableCollection<Author> _selectedAuthors;
        private ObservableCollection<Genre> _selectedGenres;

        public BookWindow(LibraryContext context)
        {
            InitializeComponent();
            _context = context;
            _book = new Book();
            _selectedAuthors = new ObservableCollection<Author>();
            _selectedGenres = new ObservableCollection<Genre>();
            Title = "Добавление книги";
            AuthorsListBox.ItemsSource = _selectedAuthors;
            GenresListBox.ItemsSource = _selectedGenres;
        }

        public BookWindow(LibraryContext context, Book book) : this(context)
        {
            _book = book;
            Title = "Редактирование книги";
            LoadBookData();
        }

        private void LoadBookData()
        {
            TitleTextBox.Text = _book.Title;
            YearTextBox.Text = _book.PublishYear.ToString();
            ISBNTextBox.Text = _book.ISBN;
            QuantityTextBox.Text = _book.QuantityInStock.ToString();

            if (_book.BookAuthors != null)
            {
                foreach (var ba in _book.BookAuthors)
                {
                    _selectedAuthors.Add(ba.Author);
                }
            }

            if (_book.BookGenres != null)
            {
                foreach (var bg in _book.BookGenres)
                {
                    _selectedGenres.Add(bg.Genre);
                }
            }
        }

        private void SelectAuthors_Click(object sender, RoutedEventArgs e)
        {
            var allAuthors = _context.Authors.ToList();
            var window = new BookMultiSelectWindow(
                "Выбор авторов",
                "Выберите авторов книги:",
                allAuthors,
                _selectedAuthors,
                "FullName"
            );
            window.Owner = this;

            if (window.ShowDialog() == true)
            {
                _selectedAuthors.Clear();
                foreach (var item in window.SelectedItems)
                {
                    _selectedAuthors.Add(item as Author);
                }
            }
        }

        private void SelectGenres_Click(object sender, RoutedEventArgs e)
        {
            var allGenres = _context.Genres.ToList();
            var window = new BookMultiSelectWindow(
                "Выбор жанров",
                "Выберите жанры книги:",
                allGenres,
                _selectedGenres,
                "Name"
            );
            window.Owner = this;

            if (window.ShowDialog() == true)
            {
                _selectedGenres.Clear();
                foreach (var item in window.SelectedItems)
                {
                    _selectedGenres.Add(item as Genre);
                }
            }
        }

        private bool IsValidISBN(string isbn)
        {
            if (string.IsNullOrWhiteSpace(isbn))
                return false;

            string cleanIsbn = isbn.Replace("-", "").Replace(" ", "");

            if (cleanIsbn.Length == 13 && long.TryParse(cleanIsbn, out _))
                return true;

            if (cleanIsbn.Length == 10)
            {
                bool isValid = cleanIsbn.Take(9).All(char.IsDigit) &&
                              (char.IsDigit(cleanIsbn[9]) || cleanIsbn[9] == 'X' || cleanIsbn[9] == 'x');
                return isValid;
            }

            return false;
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TitleTextBox.Text))
            {
                MessageBox.Show("Введите название книги", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                TitleTextBox.Focus();
                return;
            }

            if (_selectedAuthors.Count == 0)
            {
                MessageBox.Show("Выберите хотя бы одного автора", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (_selectedGenres.Count == 0)
            {
                MessageBox.Show("Выберите хотя бы один жанр", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(YearTextBox.Text, out int year) || year < 1000 || year > DateTime.Now.Year)
            {
                MessageBox.Show("Введите корректный год издания (от 1000 до текущего года)", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                YearTextBox.Focus();
                return;
            }

            if (!IsValidISBN(ISBNTextBox.Text))
            {
                MessageBox.Show("Введите корректный ISBN\n\n" +
                               "Форматы:\n" +
                               "• ISBN-13: 978-5-699-12345-6 или 9785699123456\n" +
                               "• ISBN-10: 0-7475-3269-9 или 0747532699",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                ISBNTextBox.Focus();
                return;
            }

            if (!int.TryParse(QuantityTextBox.Text, out int quantity) || quantity < 0)
            {
                MessageBox.Show("Введите корректное количество (0 или больше)", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                QuantityTextBox.Focus();
                return;
            }

            _book.Title = TitleTextBox.Text.Trim();
            _book.PublishYear = year;
            _book.ISBN = ISBNTextBox.Text.Trim();
            _book.QuantityInStock = quantity;

            try
            {
                if (_book.Id == 0)
                {
                    _context.Books.Add(_book);
                    _context.SaveChanges();

                    foreach (var author in _selectedAuthors)
                    {
                        bool exists = _context.BookAuthors.Any(ba =>
                            ba.BookId == _book.Id && ba.AuthorId == author.Id);

                        if (!exists)
                        {
                            _context.BookAuthors.Add(new BookAuthor
                            {
                                BookId = _book.Id,
                                AuthorId = author.Id
                            });
                        }
                    }

                    foreach (var genre in _selectedGenres)
                    {
                        bool exists = _context.BookGenres.Any(bg =>
                            bg.BookId == _book.Id && bg.GenreId == genre.Id);

                        if (!exists)
                        {
                            _context.BookGenres.Add(new BookGenre
                            {
                                BookId = _book.Id,
                                GenreId = genre.Id
                            });
                        }
                    }
                }
                else
                {
                    var oldAuthors = _context.BookAuthors.Where(ba => ba.BookId == _book.Id);
                    _context.BookAuthors.RemoveRange(oldAuthors);

                    var oldGenres = _context.BookGenres.Where(bg => bg.BookId == _book.Id);
                    _context.BookGenres.RemoveRange(oldGenres);

                    foreach (var author in _selectedAuthors)
                    {
                        _context.BookAuthors.Add(new BookAuthor
                        {
                            BookId = _book.Id,
                            AuthorId = author.Id
                        });
                    }

                    foreach (var genre in _selectedGenres)
                    {
                        _context.BookGenres.Add(new BookGenre
                        {
                            BookId = _book.Id,
                            GenreId = genre.Id
                        });
                    }

                    _context.Entry(_book).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
                }

                _context.SaveChanges();
                DialogResult = true;
                Close();
            }
            catch (Microsoft.EntityFrameworkCore.DbUpdateException ex)
            {
                string errorMessage = "Ошибка сохранения в базе данных:\n";

                if (ex.InnerException != null)
                {
                    errorMessage += ex.InnerException.Message;
                }
                else
                {
                    errorMessage += ex.Message;
                }

                MessageBox.Show(errorMessage, "Ошибка базы данных",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}