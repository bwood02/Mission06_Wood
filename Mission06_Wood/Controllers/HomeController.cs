using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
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
            ViewBag.Categories = _context.Categories.ToList();

            // pass a new Movie object with default values so the form bindings work properly
            return View(new Movie());
        }

        [HttpPost]
        public IActionResult MovieForm(Movie response)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Categories = _context.Categories.ToList();
                return View(response);
            }

            _context.Movies.Add(response);
            _context.SaveChanges();

            return View("Confirmation", response);
        }

        public IActionResult MovieList()
        {
            var movies = _context.Movies
                .Include(m => m.Category) // load the related Category data for each movie
                .ToList();
            return View(movies);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var movieToEdit = _context.Movies
                .Include(m => m.Category)
                .Single(x => x.MovieId == id); // .Single looks for one record (the PK is unique, so it'll only return one record) 

            ViewBag.Categories = _context.Categories.ToList();
            return View("MovieForm", movieToEdit);
        }

        [HttpPost]
        public IActionResult Edit(Movie updatedInfo)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Categories = _context.Categories.ToList();
                return View("MovieForm", updatedInfo);
            }

            _context.Movies.Update(updatedInfo);
            _context.SaveChanges();
            return RedirectToAction("MovieList");
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var movieToDelete = _context.Movies
                .Include(m => m.Category) 
                .Single(x => x.MovieId == id); 

            return View(movieToDelete); // pass movie to Delete.cshtml view
        }

        [HttpPost]
        public IActionResult Delete(Movie movie)
        {
            _context.Movies.Remove(movie); 
            _context.SaveChanges(); 
            return RedirectToAction("MovieList"); 
        }
    }
}
