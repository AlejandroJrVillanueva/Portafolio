using Microsoft.AspNetCore.Mvc;
using Portafolio.Models;
using System.Diagnostics;

namespace Portafolio.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            var projects = GetProjects().Take(3).ToList();
            var model =  new HomeIndexViewModel() { Projects = projects};
            return View(model);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        private List<ProjectViewModel> GetProjects()
        {
            return new List<ProjectViewModel>() {
                new ProjectViewModel
                {
                    Title = "Amazon",
                    Description = "Page about news in Angular ",
                    ImageUrl = "/images/amazon.png"
                },
                new ProjectViewModel
                {
                    Title = "New York Times",
                    Description = "Page about news in Angular ",
                    ImageUrl = "/images/nyt.png"
                },
                new ProjectViewModel
                {
                    Title = "reddit",
                    Description = "Page about news in Angular ",
                    ImageUrl = "/images/reddit.png"
                },
                new ProjectViewModel
                {
                    Title = "steam",
                    Description = "Page about news in Angular ",
                    ImageUrl = "/images/steam.png"
                }
            };
        }
    }
}
