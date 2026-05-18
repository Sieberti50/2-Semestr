using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace PlanLekcji
{
    public partial class MainWindow : Window
    {
        public ObservableCollection<string> Subjects { get; } = new();

        public MainWindow()
        {
            InitializeComponent();
            DataContext = this;
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            AddNewSubject();
        }

        private void RemoveButton_Click(object sender, RoutedEventArgs e)
        {
            if (SubjectsListBox.SelectedItem is not string subjectToRemove) 
                return;

            var result = MessageBox.Show(
                $"Usunąć przedmiot \"{subjectToRemove}\"?",
                "Potwierdź usunięcie",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                Subjects.Remove(subjectToRemove);
            }
        }

        private void SubjectsListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            RemoveButton.IsEnabled = SubjectsListBox.SelectedItem != null;
        }

        private void SubjectTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                AddNewSubject();
                e.Handled = true;
            }
        }

        private void AddNewSubject()
        {
            string input = (SubjectTextBox.Text ?? "").Trim();

            if (string.IsNullOrEmpty(input))
            {
                MessageBox.Show("Podaj nazwę przedmiotu.", "Błąd", 
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            if (Subjects.Contains(input))
            {
                MessageBox.Show("Taki przedmiot już istnieje.", "Informacja", 
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            Subjects.Add(input);
            SubjectTextBox.Clear();
            SubjectTextBox.Focus();
            SubjectsListBox.SelectedItem = input;
        }
    }
}