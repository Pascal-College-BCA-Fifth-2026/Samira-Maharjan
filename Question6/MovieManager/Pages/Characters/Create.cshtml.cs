using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MovieManager.Data;
using MovieManager.Models;

namespace MovieManager.Pages.Characters
{
    public class CreateModel : PageModel
    {
        private readonly MovieContext _context;

        public CreateModel(MovieContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Character Character { get; set; } = new();

        public SelectList MovieList { get; set; }

        public SelectList ActorList { get; set; }

        public void OnGet()
        {
            MovieList = new SelectList(_context.Movies.ToList(), "ID", "Title");
            ActorList = new SelectList(_context.Actors.ToList(), "ID", "Name");
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                MovieList = new SelectList(_context.Movies.ToList(), "ID", "Title");
                ActorList = new SelectList(_context.Actors.ToList(), "ID", "Name");
                return Page();
            }

            _context.Characters.Add(Character);
            _context.SaveChanges();

            return RedirectToPage("/Index");
        }
    }
}