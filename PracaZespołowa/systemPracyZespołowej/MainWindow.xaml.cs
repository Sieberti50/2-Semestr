using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using systemPracyZespołowej.Models;

namespace systemPracyZespołowej
{
    public partial class MainWindow : Window
    {
        private readonly string _storagePath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), 
            "TeamWorkSystem", "project.json");

        public ProjectModel Project { get; set; } = new ProjectModel();

        public MainWindow()
        {
            InitializeComponent();
            DataContext = this;

            LoadSampleData();
            InitializeEventHandlers();
            RefreshData();
        }

        private void LoadSampleData()
        {
            Project.Roles.Add(new Role("Manager") { Users = { "Anna" } });
            Project.Roles.Add(new Role("Developer") { Users = { "Marek", "Basia" } });

            Project.Stages.Add(new Stage 
            { 
                Name = "Planowanie", 
                Description = "Zdefiniuj zakres i wymagania projektu." 
            });
            
            Project.Stages.Add(new Stage 
            { 
                Name = "Realizacja", 
                Description = "Implementacja zaplanowanych funkcjonalności." 
            });
        }

        private void InitializeEventHandlers()
        {
            lstRole.SelectionChanged += (s, e) => UpdateUsersList();
            lstEtapy.SelectionChanged += (s, e) => LoadSelectedStageDetails();
        }

        private void RefreshData()
        {
            lstRole.ItemsSource = Project.Roles;
            lstEtapy.ItemsSource = Project.Stages;

            if (Project.Roles.Count > 0)
            {
                lstRole.SelectedIndex = 0;
            }

            if (Project.Stages.Count > 0)
            {
                lstEtapy.SelectedIndex = 0;
            }
        }

        private void UpdateUsersList()
        {
            if (lstRole.SelectedItem is Role selectedRole)
            {
                lstUzytkownicyRoli.ItemsSource = selectedRole.Users;
            }
            else
            {
                lstUzytkownicyRoli.ItemsSource = null;
            }
        }

        private void BtnAddRole_Click(object sender, RoutedEventArgs e)
        {
            string roleName = txtNowaRola.Text?.Trim();
            if (string.IsNullOrEmpty(roleName))
            {
                MessageBox.Show("Podaj nazwę roli.", "Błąd", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            Project.Roles.Add(new Role(roleName));
            txtNowaRola.Clear();
            lstRole.SelectedIndex = Project.Roles.Count - 1;
        }

        private void BtnAddUser_Click(object sender, RoutedEventArgs e)
        {
            string userName = txtNowyUzytkownik.Text?.Trim();
            if (string.IsNullOrEmpty(userName) || lstRole.SelectedItem is not Role role)
            {
                MessageBox.Show("Wybierz rolę i wpisz nazwę użytkownika.", "Błąd", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            role.Users.Add(userName);
            txtNowyUzytkownik.Clear();
        }

        private void BtnAddStage_Click(object sender, RoutedEventArgs e)
        {
            string stageName = txtNowyEtap.Text?.Trim();
            if (string.IsNullOrEmpty(stageName))
            {
                MessageBox.Show("Podaj nazwę etapu.", "Błąd", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var newStage = new Stage { Name = stageName };
            Project.Stages.Add(newStage);
            txtNowyEtap.Clear();
            lstEtapy.SelectedItem = newStage;
        }

        private void LoadSelectedStageDetails()
        {
            if (lstEtapy.SelectedItem is Stage stage)
            {
                txtOpisEtapu.Text = stage.Description ?? string.Empty;
                lstKomentarze.ItemsSource = stage.Comments;
                lstHistoria.ItemsSource = stage.History;
            }
        }

        private void TxtStageDescription_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (lstEtapy.SelectedItem is Stage stage)
            {
                stage.Description = txtOpisEtapu.Text;
                stage.History.Add(new ChangeHistoryEntry 
                { 
                    Author = "System", 
                    Description = "Zmieniono opis etapu." 
                });
            }
        }

        private void BtnAddComment_Click(object sender, RoutedEventArgs e)
        {
            if (lstEtapy.SelectedItem is not Stage stage)
            {
                MessageBox.Show("Najpierw wybierz etap projektu.", "Informacja", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            string author = txtAutorKomentarza.Text?.Trim();
            string text = txtKomentarz.Text?.Trim();

            if (string.IsNullOrEmpty(author) || string.IsNullOrEmpty(text))
            {
                MessageBox.Show("Uzupełnij autora oraz treść komentarza.", "Błąd", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var comment = new Comment { Author = author, Text = text };
            stage.Comments.Add(comment);
            stage.History.Add(new ChangeHistoryEntry 
            { 
                Author = author, 
                Description = $"Dodano komentarz: {Truncate(text)}" 
            });

            txtKomentarz.Clear();
        }

        private static string Truncate(string text, int maxLength = 60)
        {
            if (string.IsNullOrEmpty(text)) return string.Empty;
            return text.Length <= maxLength ? text : text.Substring(0, maxLength) + "...";
        }
    }
}