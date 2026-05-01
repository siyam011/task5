using Microsoft.AspNetCore.Mvc;
using Task5.Services;

namespace Task5.Controllers
{
    public class HomeController : Controller
    {
        private readonly ISongService _songService;

        public HomeController(ISongService songService)
        {
            _songService = songService;
        }

        // Main Page
        public IActionResult Index()
        {
            return View();
        }

        //  AJAX API
        [HttpGet]
        public IActionResult GetSongs(long seed, int page, string region, double avgLikes)
        {
            var songs = _songService.GenerateSongs(seed, page, 10, region, avgLikes);

            return Json(new
            {
                data = songs,
                totalPages = 10
            });
        }
    }
}