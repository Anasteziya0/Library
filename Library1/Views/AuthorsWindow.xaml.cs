using System;
using System.Linq;
using System.Windows;
using LibraryManagement.Data;
using LibraryManagement.Models;

namespace LibraryManagement.Views
{
    public partial class AuthorsWindow : Window
    {
        private LibraryContext _context;

        public AuthorsWindow(LibraryContext context)
        {
            InitializeComponent();
            _context = context;
            LoadAuthors();
        }

        private void LoadAuthors()
        {
            AuthorsDataGrid.ItemsSource = _context.Authors
                .OrderBy(a => a.LastName)
                .ThenBy(a => a.FirstName)
                .ToList();
        }

        private void AddAuthor_Click(object sender, RoutedEventArgs e)
        {
            var window = new AuthorWindow(_context);
            window.Owner = this;
            if (window.ShowDialog() == true)
            {
                LoadAuthors();
            }
        }

        private void EditAuthor_Click(object sender, RoutedEventArgs e)
        {
            var selectedAuthor = AuthorsDataGrid.SelectedItem as Author;
            if (selectedAuthor == null)
            {
                MessageBox.Show("Выберите автора для редактирования");
                return;
            }

            var window = new AuthorWindow(_context, selectedAuthor);
            window.Owner = this;
            if (window.ShowDialog() == true)
            {
                LoadAuthors();
            }
        }

        private void DeleteAuthor_Click(object sender, RoutedEventArgs e)
        {
            var selectedAuthor = AuthorsDataGrid.SelectedItem as Author;
            if (selectedAuthor == null)
            {
                MessageBox.Show("Выберите автора для удаления");
                return;
            }

            if (_context.BookAuthors.Any(ba => ba.AuthorId == selectedAuthor.Id))
            {
                MessageBox.Show($"Нельзя удалить автора {selectedAuthor.FullName}, так как у него есть книги в библиотеке.");
                return;
            }

            var result = MessageBox.Show($"Удалить автора {selectedAuthor.FullName}?",
                "Подтверждение", MessageBoxButton.YesNo);

            if (result == MessageBoxResult.Yes)
            {
                _context.Authors.Remove(selectedAuthor);
                _context.SaveChanges();
                LoadAuthors();
            }
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}