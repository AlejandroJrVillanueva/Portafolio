using Portafolio.Models;

namespace Portafolio.Services
{
    public interface IProjectRepository
    {
        List<ProjectViewModel> GetProjects();
    }

    public class ProjectRepository: IProjectRepository
    {
        public List<ProjectViewModel> GetProjects()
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
