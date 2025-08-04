using Microsoft.AspNetCore.Mvc;
using MyWebAssessment.Models;
using Microsoft.EntityFrameworkCore;


namespace MyWebAssessment.Controllers
{
    public class WorkSheetController : Controller
    {
        private readonly AppDbContext _context;

        public WorkSheetController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            ViewBag.Projects = _context.Projects.ToList();
            return View();
        }

        [HttpGet]
        public JsonResult GetTasks(int projectId)
        {
            var tasks = _context.TaskItems
                .Where(task => task.ProjectId == projectId)
                .Select(task => new { task.Id, task.Name })
                .ToList();
            return Json(tasks);
        }
    }
}