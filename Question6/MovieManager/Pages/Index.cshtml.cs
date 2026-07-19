using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MovieManager.Data;
using MovieManager.Models;

namespace MovieManager.Pages
{
    public class IndexModel : PageModel
    {
       
        private readonly MovieContext _context;

        public IndexModel(MovieContext context)
        {
            _context = context;
        }

        public IList<Movie> FlopMovies { get; set; } = new List<Movie>();

        public IList<Character> HighestPaidActors { get; set; } = new List<Character>();
        public IList<Character> AllCharacters { get; set; } = new List<Character>();

        public void OnGet()
        {
        
            // Top 10 flop movies (lowest gross)
            FlopMovies = _context.Movies
                .OrderBy(m => m.Gross)
                .Take(10)
                .ToList();

            // Top 5 highest paid actors
            HighestPaidActors = _context.Characters
                .Include(c => c.Actor)
                .Include(c => c.Movie)
                .OrderByDescending(c => c.Pay)
                .Take(5)
                .ToList();
                
            AllCharacters = _context.Characters
.Include(c => c.Movie)
.Include(c => c.Actor)
.ToList();
        }
    }
}