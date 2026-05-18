using System.Collections.Generic;
using System.Linq;
using filmy.Models;

namespace filmy.Services
{
    public class InMemoryMovieRepository : IMovieRepository
    {
        private readonly List<Movie> _movies = new()
        {
            new Movie { Title = "Incepcja", Year = 2010, Genre = "Sci-Fi" },
            new Movie { Title = "Matrix", Year = 1999, Genre = "Sci-Fi" },
            new Movie { Title = "Amélie", Year = 2001, Genre = "Drama" }
        };

        public IEnumerable<Movie> GetAll()
        {
            return _movies.ToList();
        }

        public void Add(Movie movie)
        {
            if (movie != null)
            {
                _movies.Add(movie);
            }
        }

        public void Remove(Movie movie)
        {
            if (movie == null) return;

            var existing = _movies.FirstOrDefault(m => m.Id == movie.Id);
            if (existing != null)
            {
                _movies.Remove(existing);
            }
        }
    }
}