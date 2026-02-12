using Microsoft.AspNetCore.Mvc;
using Mission06_Wood.Models;
using System.Diagnostics;

namespace Mission06_Wood.Controllers
{
    public class HomeController : Controller
    {
        private MovieFormContext _context; // create a private variable to hold the context (DB session)

        public HomeController(MovieFormContext temp) // create an instance of the context (DB session) in the constructor
        {
            _context = temp;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult KnowJoel()
        {
            return View();
        }

        [HttpGet]
        public IActionResult MovieForm()
        {
            return View();
        }

        [HttpPost]
        public IActionResult MovieForm(Movie response)
        {
            if (!ModelState.IsValid)
            {
                return View(response);
            }

            _context.Movies.Add(response); // add the movie to the DB
            _context.SaveChanges();

            return View("Confirmation", response);
        }
    }
}
