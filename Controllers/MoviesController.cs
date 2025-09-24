using System.Linq;
using System.Web.Mvc;
using MvcMovie.Models;

namespace MvcMovie.Controllers
{
    public class MoviesController : Controller
    {
        private MovieDBContext db = new MovieDBContext();

        public ActionResult Index()
        {
            ViewBag.Title = "My Movie List";
            var movies = db.Movies.ToList();
            return View(movies);
        }

        public ActionResult Details(int id)
        {
            var movie = db.Movies.Find(id);
            if (movie == null) return HttpNotFound();
            return View(movie);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}