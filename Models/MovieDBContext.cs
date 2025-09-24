using System;
using System.Collections.Generic;
using System.Data.Entity;

namespace MvcMovie.Models
{
    public class MovieDBContext : DbContext
    {
        public MovieDBContext() : base("MovieDBContext") { }
        public DbSet<Movie> Movies { get; set; }
    }

    public class MovieDBInitializer : DropCreateDatabaseIfModelChanges<MovieDBContext>
    {
        protected override void Seed(MovieDBContext context)
        {
            var movies = new List<Movie>
            {
                new Movie { Title = "The Shawshank Redemption", ReleaseDate = DateTime.Parse("1994-09-10"), Genre = "Drama", Price = 9.99M, Director = "Frank Darabont" },
                new Movie { Title = "The Godfather", ReleaseDate = DateTime.Parse("1972-03-24"), Genre = "Crime", Price = 12.99M, Director = "Francis Ford Coppola" },
                new Movie { Title = "Inception", ReleaseDate = DateTime.Parse("2010-07-16"), Genre = "Sci-Fi", Price = 10.99M, Director = "Christopher Nolan" }
            };

            movies.ForEach(m => context.Movies.Add(m));
            context.SaveChanges();
        }
    }
}