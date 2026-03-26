using Microsoft.AspNetCore.Mvc;
using MyMvcTaskManager.Models;  
namespace MyMvcTaskManager.Controllers
{
    public class TaskController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TaskController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var tasks = _context.Tasks.ToList();
            return View(tasks);
        }

        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(TaskModel task)
        {
            if (ModelState.IsValid)
            {
                _context.Tasks.Add(task);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(task);
        }

        public IActionResult Delete(int id)
        {
            var taskInDb = _context.Tasks.Find(id);

            if (taskInDb !=null)
            {
                _context.Tasks.Remove(taskInDb);

                _context.SaveChanges();

            }
            return RedirectToAction("Index");
        }

        public IActionResult ToggleStatus(int id)
        {
            var taskInDb = _context.Tasks.Find(id);

            if (taskInDb != null)
            {
                taskInDb.IsCompleted = !taskInDb.IsCompleted;

                _context.SaveChanges();
            }
            return RedirectToAction("Index");

        }
    }
}
