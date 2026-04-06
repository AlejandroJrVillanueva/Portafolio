using Microsoft.AspNetCore.Mvc;
using Portafolio.Models;
using Portafolio.Services;
using System.Diagnostics;

namespace Portafolio.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IProjectRepository _projectRepository;

        public HomeController(ILogger<HomeController> logger, IProjectRepository projectRepository)
        {
            _logger = logger;
            this._projectRepository = projectRepository;
        }

        public IActionResult Index()
        {
            var projects = _projectRepository.GetProjects().Take(2).ToList();
            var model =  new HomeIndexViewModel() { Projects = projects};
            return View(model);
        }

        public IActionResult Projects()
        {
            var projects = _projectRepository.GetProjects();
            return View(projects);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

    }
}
