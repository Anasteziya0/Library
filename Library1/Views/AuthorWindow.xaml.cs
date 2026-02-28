using System;
using System.Linq;
using System.Windows;
using LibraryManagement.Data;
using LibraryManagement.Models;

namespace LibraryManagement.Views
{
    public partial class AuthorWindow : Window
    {
        private LibraryContext _context;
        private Author _author;
        private bool _isEditMode;

        public AuthorWindow(LibraryContext context)
        {
            InitializeComponent();
            _context = context;
            _author = new Author();
            _isEditMode = false;
            BirthDatePicker.SelectedDate = DateTime.Today.AddYears(-30);
            Title = "Добавление автора";
            AddAnotherButton.Visibility = Visibility.Visible;
        }

        public AuthorWindow(LibraryContext context, Author author) : this(context)
        {
            _author = author;
            _isEditMode = true;
            Title = "Редактирование автора";
            LoadAuthorData();
            AddAnotherButton.Visibility = Visibility.Collapsed;
            SaveButton.Content = "Сохранить";
        }

        private void LoadAuthorData()
        {
            FirstNameTextBox.Text = _author.FirstName;
            LastNameTextBox.Text = _author.LastName;
            BirthDatePicker.SelectedDate = _author.BirthDate;
            CountryTextBox.Text = _author.Country;
        }

        private bool IsAuthorExists(string firstName, string lastName, int excludeId = 0)
        {
            return _context.Authors.Any(a =>
                a.FirstName.ToLower() == firstName.ToLower() &&
                a.LastName.ToLower() == lastName.ToLower() &&
                a.Id != excludeId);
        }

        private void ClearForm()
        {
            FirstNameTextBox.Clear();
            LastNameTextBox.Clear();
            BirthDatePicker.SelectedDate = DateTime.Today.AddYears(-30);
            CountryTextBox.Clear();
            FirstNameTextBox.Focus();
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(FirstNameTextBox.Text))
            {
                MessageBox.Show("Введите имя автора", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                FirstNameTextBox.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(LastNameTextBox.Text))
            {
                MessageBox.Show("Введите фамилию автора", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                LastNameTextBox.Focus();
                return;
            }

            if (BirthDatePicker.SelectedDate == null)
            {
                MessageBox.Show("Выберите дату рождения", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                BirthDatePicker.Focus();
                return;
            }

            string firstName = FirstNameTextBox.Text.Trim();
            string lastName = LastNameTextBox.Text.Trim();

            if (IsAuthorExists(firstName, lastName, _author.Id))
            {
                MessageBox.Show($"Автор {firstName} {lastName} уже существует в базе данных!",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            _author.FirstName = firstName;
            _author.LastName = lastName;
            _author.BirthDate = BirthDatePicker.SelectedDate.Value;
            _author.Country = CountryTextBox.Text?.Trim();

            try
            {
                if (_author.Id == 0)
                {
                    _context.Authors.Add(_author);
                }
                else
                {
                    _context.Entry(_author).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
                }

                _context.SaveChanges();

                if (_isEditMode)
                {
                    DialogResult = true;
                    Close();
                }
                else
                {
                    MessageBox.Show($"Автор {firstName} {lastName} успешно добавлен!",
                        "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

                    _author = new Author();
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