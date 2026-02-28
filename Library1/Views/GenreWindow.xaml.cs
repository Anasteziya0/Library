using System;
using System.Linq;
using System.Windows;
using LibraryManagement.Data;
using LibraryManagement.Models;

namespace LibraryManagement.Views
{
    public partial class GenreWindow : Window
    {
        private LibraryContext _context;
        private Genre _genre;
        private bool _isEditMode;

        public GenreWindow(LibraryContext context)
        {
            InitializeComponent();
            _context = context;
            _genre = new Genre();
            _isEditMode = false;
            Title = "Добавление жанра";
            AddAnotherButton.Visibility = Visibility.Visible;
        }

        public GenreWindow(LibraryContext context, Genre genre) : this(context)
        {
            _genre = genre;
            _isEditMode = true;
            Title = "Редактирование жанра";
            LoadGenreData();
            AddAnotherButton.Visibility = Visibility.Collapsed;
            SaveButton.Content = "Сохранить";
        }

        private void LoadGenreData()
        {
            NameTextBox.Text = _genre.Name;
            DescriptionTextBox.Text = _genre.Description;
        }

        // ПРОВЕРКА НА СУЩЕСТВОВАНИЕ ЖАНРА (регистронезависимая)
        private bool IsGenreExists(string name, int excludeId = 0)
        {
            return _context.Genres.Any(g =>
                g.Name.ToLower() == name.ToLower() &&
                g.Id != excludeId);
        }

        private void ClearForm()
        {
            NameTextBox.Clear();
            DescriptionTextBox.Clear();
            NameTextBox.Focus();
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            // Валидация
            if (string.IsNullOrWhiteSpace(NameTextBox.Text))
            {
                MessageBox.Show("Введите название жанра", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                NameTextBox.Focus();
                return;
            }

            string genreName = NameTextBox.Text.Trim();

            // ПРОВЕРКА НА ДУБЛИКАТ
            if (IsGenreExists(genreName, _genre.Id))
            {
                MessageBox.Show($"Жанр '{genreName}' уже существует в базе данных!\n\n" +
                               "Пожалуйста, проверьте список жанров.",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Заполнение данных
            _genre.Name = genreName;
            _genre.Description = DescriptionTextBox.Text?.Trim();

            try
            {
                if (_genre.Id == 0)
                {
                    _context.Genres.Add(_genre);
                }
                else
                {
                    _context.Entry(_genre).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
                }

                _context.SaveChanges();

                if (_isEditMode)
                {
                    DialogResult = true;
                    Close();
                }
                else
                {
                    MessageBox.Show($"Жанр '{genreName}' успешно добавлен!",
                        "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

                    _genre = new Genre();
                    ClearForm();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void AddAnotherButton_Click(object sender, RoutedEventArgs e)
        {
            ClearForm();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}