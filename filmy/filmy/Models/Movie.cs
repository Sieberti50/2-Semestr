using System;

namespace filmy.Models
{
    public class Movie
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public int Year { get; set; }
        public string Genre { get; set; }

        public Movie()
        {
            Id = Guid.NewGuid();
            Title = string.Empty;
            Genre = string.Empty;
        }
    }
}