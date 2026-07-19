using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using MovieManager.Data;
using MovieManager.Models;

namespace MovieManager.Pages.Characters
{
    public class EditModel : PageModel
    {
        private readonly MovieContext _context;

        public EditModel(MovieContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Character Character { get; set; } = default!;

        public SelectList MovieList { get; set; } = default!;
        public SelectList ActorList { get; set; } = default!;

        public IActionResult OnGet(int id)
        {
            Character = _context.Characters.Find(id);

            if (Character == null)
                return NotFound();

            MovieList = new SelectList(_context.Movies, "ID", "Title", Character.MovieID);
            ActorList = new SelectList(_context.Actors, "ID", "Name", Character.ActorID);

            return Page();
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                MovieList = new SelectList(_context.Movies, "ID", "Title", Character.MovieID);
                ActorList = new SelectList(_context.Actors, "ID", "Name", Character.ActorID);

                return Page();
            }

            _context.Characters.Update(Character);
            _context.SaveChanges();

            return RedirectToPage("/Index");
        }
    }
}