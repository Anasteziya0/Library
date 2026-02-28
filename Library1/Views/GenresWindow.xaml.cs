using System;
using System.Linq;
using System.Windows;
using LibraryManagement.Data;
using LibraryManagement.Models;

namespace LibraryManagement.Views
{
    public partial class GenresWindow : Window
    {
        private LibraryContext _context;

        public GenresWindow(LibraryContext context)
        {
            InitializeComponent();
            _context = context;
            LoadGenres();
        }

        private void LoadGenres()
        {
            GenresDataGrid.ItemsSource = _context.Genres
                .OrderBy(g => g.Name)
                .ToList();
        }

        private void AddGenre_Click(object sender, RoutedEventArgs e)
        {
            var window = new GenreWindow(_context);
            window.Owner = this;
            if (window.ShowDialog() == true)
            {
                LoadGenres();
            }
        }

        private void EditGenre_Click(object sender, RoutedEventArgs e)
        {
            var selectedGenre = GenresDataGrid.SelectedItem as Genre;
            if (selectedGenre == null)
            {
                MessageBox.Show("Выберите жанр для редактирования");
                return;
            }

            var window = new GenreWindow(_context, selectedGenre);
            window.Owner = this;
            if (window.ShowDialog() == true)
            {
                LoadGenres();
            }
        }

        private void DeleteGenre_Click(object sender, RoutedEventArgs e)
        {
            var selectedGenre = GenresDataGrid.SelectedItem as Genre;
            if (selectedGenre == null)
            {
                MessageBox.Show("Выберите жанр для удаления");
                return;
            }

            if (_context.BookGenres.Any(bg => bg.GenreId == selectedGenre.Id))
            {
                MessageBox.Show($"Нельзя удалить жанр '{selectedGenre.Name}', так как существуют книги, относящиеся к этому жанру.");
                return;
            }

            var result = MessageBox.Show($"Удалить жанр '{selectedGenre.Name}'?",
                "Подтверждение", MessageBoxButton.YesNo);

            if (result == MessageBoxResult.Yes)
            {
                _context.Genres.Remove(selectedGenre);
                _context.SaveChanges();
                LoadGenres();
            }
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}