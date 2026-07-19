using Microsoft.EntityFrameworkCore;
using MovieManager.Models;

namespace MovieManager.Data
{
    public class MovieContext : DbContext
    {
        public MovieContext(DbContextOptions<MovieContext> options)
            : base(options)
        {
        }

        public DbSet<Movie> Movies => Set<Movie>();

        public DbSet<Actor> Actors => Set<Actor>();

        public DbSet<Character> Characters => Set<Character>();
    }
}