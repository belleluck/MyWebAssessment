using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyWebAssessment.Models;

namespace MyWebAssessment.Controllers
{
    public class SetupController : Controller
    {

        private readonly AppDbContext _context;

        public SetupController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var projects = _context.Projects.Include(p => p.Tasks).ToList();
            return View(projects);
        }

        [HttpPost]
        public IActionResult AddProject(string name)
        {
            if (!string.IsNullOrWhiteSpace(name))
            {
                _context.Projects.Add(new ProjectModel { Name = name });
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult AddTask(string name, int projectId)
        {
            if (!string.IsNullOrWhiteSpace(name))
            {
                _context.TaskItems.Add(new TaskItemModel { Name = name, ProjectId = projectId });
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }
    }
}