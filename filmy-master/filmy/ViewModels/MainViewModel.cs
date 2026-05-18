using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows.Data;
using System.Windows.Input;
using filmy.Helpers;
using filmy.Models;
using filmy.Services;

namespace filmy.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private readonly IMovieRepository _repository;

        public ObservableCollection<Movie> Movies { get; } = new();
        public ICollectionView MoviesView { get; }

        private string _searchText = string.Empty;
        public string SearchText
        {
            get => _searchText;
            set
            {
                if (_searchText == value) return;
                _searchText = value;
                OnPropertyChanged(nameof(SearchText));
                MoviesView.Refresh();
            }
        }

        private string _selectedGenre = "Wszystkie";
        public string SelectedGenre
        {
            get => _selectedGenre;
            set
            {
                if (_selectedGenre == value) return;
                _selectedGenre = value;
                OnPropertyChanged(nameof(SelectedGenre));
                MoviesView.Refresh();
            }
        }

        public ObservableCollection<string> AvailableGenres { get; } = new();

        private string _titleInput = string.Empty;
        public string TitleInput
        {
            get => _titleInput;
            set
            {
                if (_titleInput == value) return;
                _titleInput = value;
                OnPropertyChanged(nameof(TitleInput));
                RefreshAddCommand();
            }
        }

        private int _yearInput = DateTime.Now.Year;
        public int YearInput
        {
            get => _yearInput;
            set
            {
                if (_yearInput == value) return;
                _yearInput = value;
                OnPropertyChanged(nameof(YearInput));
            }
        }

        private string _genreInput = string.Empty;
        public string GenreInput
        {
            get => _genreInput;
            set
            {
                if (_genreInput == value) return;
                _genreInput = value;
                OnPropertyChanged(nameof(GenreInput));
            }
        }

        private Movie? _selectedMovie;
        public Movie? SelectedMovie
        {
            get => _selectedMovie;
            set
            {
                _selectedMovie = value;
                OnPropertyChanged(nameof(SelectedMovie));
                RefreshRemoveCommand();
            }
        }

        public ICommand AddCommand { get; private set; }
        public ICommand RemoveCommand { get; private set; }
        public ICommand ClearFiltersCommand { get; private set; }

        public MainViewModel(IMovieRepository repository)
        {
            _repository = repository;

            foreach (var movie in _repository.GetAll())
                Movies.Add(movie);

            MoviesView = CollectionViewSource.GetDefaultView(Movies);
            MoviesView.Filter = ApplyFilter;

            RefreshGenresList();

            AddCommand = new RelayCommand(_ => AddNewMovie(), _ => !string.IsNullOrWhiteSpace(TitleInput));
            RemoveCommand = new RelayCommand(_ => RemoveSelectedMovie(), _ => SelectedMovie != null);
            ClearFiltersCommand = new RelayCommand(_ => ResetFilters());
        }

        private bool ApplyFilter(object? item)
        {
            if (item is not Movie movie) return false;

            bool textMatch = string.IsNullOrWhiteSpace(SearchText) ||
                             movie.Title.IndexOf(SearchText, StringComparison.OrdinalIgnoreCase) >= 0;

            bool genreMatch = SelectedGenre == "Wszystkie" ||
                              string.Equals(movie.Genre, SelectedGenre, StringComparison.OrdinalIgnoreCase);

            return textMatch && genreMatch;
        }

        private void AddNewMovie()
        {
            var movie = new Movie
            {
                Title = TitleInput.Trim(),
                Year = YearInput,
                Genre = string.IsNullOrWhiteSpace(GenreInput) ? string.Empty : GenreInput.Trim()
            };

            _repository.Add(movie);
            Movies.Add(movie);

            RefreshGenresList();

            TitleInput = string.Empty;
            YearInput = DateTime.Now.Year;
            GenreInput = string.Empty;

            RefreshAddCommand();
        }

        private void RemoveSelectedMovie()
        {
            if (SelectedMovie == null) return;

            _repository.Remove(SelectedMovie);
            Movies.Remove(SelectedMovie);
            SelectedMovie = null;

            RefreshGenresList();
        }

        private void ResetFilters()
        {
            SearchText = string.Empty;
            SelectedGenre = "Wszystkie";
        }

        private void RefreshGenresList()
        {
            var genres = Movies
                .Select(m => m.Genre)
                .Where(g => !string.IsNullOrWhiteSpace(g))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(g => g)
                .ToList();

            AvailableGenres.Clear();
            AvailableGenres.Add("Wszystkie");

            foreach (var genre in genres)
                AvailableGenres.Add(genre);

            if (!AvailableGenres.Contains(SelectedGenre))
                SelectedGenre = "Wszystkie";
        }

        private void RefreshAddCommand()
        {
            if (AddCommand is RelayCommand cmd)
                cmd.RaiseCanExecuteChanged();
        }

        private void RefreshRemoveCommand()
        {
            if (RemoveCommand is RelayCommand cmd)
                cmd.RaiseCanExecuteChanged();
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}