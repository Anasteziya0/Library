using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;

namespace LibraryManagement.Views
{
    public partial class BookMultiSelectWindow : Window
    {
        public ObservableCollection<object> AvailableItems { get; set; }
        public ObservableCollection<object> SelectedItems { get; set; }

        public BookMultiSelectWindow(string title, string instruction,
                                     IEnumerable available,
                                     IEnumerable selected,
                                     string displayMemberPath = "Name")
        {
            InitializeComponent();

            this.Title = title;
            InstructionTextBlock.Text = instruction;

            AvailableItems = new ObservableCollection<object>();
            SelectedItems = new ObservableCollection<object>();

            var selectedSet = new HashSet<object>();

            if (selected != null)
            {
                foreach (var item in selected)
                {
                    if (!selectedSet.Contains(item))
                    {
                        selectedSet.Add(item);
                        SelectedItems.Add(item);
                    }
                }
            }

            foreach (var item in available)
            {
                if (!selectedSet.Contains(item))
                {
                    AvailableItems.Add(item);
                }
            }

            AvailableListBox.ItemsSource = AvailableItems;
            AvailableListBox.DisplayMemberPath = displayMemberPath;

            SelectedListBox.ItemsSource = SelectedItems;
            SelectedListBox.DisplayMemberPath = displayMemberPath;
        }

        private void AddSelected_Click(object sender, RoutedEventArgs e)
        {
            var selected = AvailableListBox.SelectedItems.Cast<object>().ToList();
            foreach (var item in selected)
            {
                if (!SelectedItems.Contains(item))
                {
                    AvailableItems.Remove(item);
                    SelectedItems.Add(item);
                }
            }
        }

        private void AddAll_Click(object sender, RoutedEventArgs e)
        {
            var all = AvailableItems.ToList();
            foreach (var item in all)
            {
                if (!SelectedItems.Contains(item))
                {
                    SelectedItems.Add(item);
                }
            }
            AvailableItems.Clear();
        }

        private void RemoveSelected_Click(object sender, RoutedEventArgs e)
        {
            var selected = SelectedListBox.SelectedItems.Cast<object>().ToList();
            foreach (var item in selected)
            {
                if (!AvailableItems.Contains(item))
                {
                    SelectedItems.Remove(item);
                    AvailableItems.Add(item);
                }
            }
        }

        private void RemoveAll_Click(object sender, RoutedEventArgs e)
        {
            var all = SelectedItems.ToList();
            foreach (var item in all)
            {
                if (!AvailableItems.Contains(item))
                {
                    AvailableItems.Add(item);
                }
            }
            SelectedItems.Clear();
        }

        private void OkButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = true;
            Close();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}