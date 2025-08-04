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
            var workSheets = _context.WorkSheetEntries
                .Include(w => w.Project)
                .Include(w => w.TaskItem)
                .ToList();

            return View(workSheets); 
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

        [HttpPost]
        public JsonResult Add([FromBody] WorkSheetEntryModel model)
        {
            // Parse input
            if (model == null || model.ProjectId == 0 || model.TaskItemId == 0) return Json(new { success = false });

            // Check for duplicate
            var exists = _context.WorkSheetEntries.Any(w =>
                w.Date == model.Date &&
                w.ProjectId == model.ProjectId &&
                w.TaskItemId == model.TaskItemId);

            if (exists) return Json(new { success = false, message = "Duplicate record." });

            _context.WorkSheetEntries.Add(model);
            _context.SaveChanges();
            return Json(new { success = true });
        }

        [HttpDelete]
        public JsonResult Delete(int id)
        {
            var item = _context.WorkSheetEntries.Find(id);
            if (item == null) return Json(new { success = false });

            _context.WorkSheetEntries.Remove(item);
            _context.SaveChanges();
            return Json(new { success = true });
        }

    }
}