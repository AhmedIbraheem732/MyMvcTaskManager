using Microsoft.AspNetCore.Mvc;
using MyMvcTaskManager.Models;
using System.Diagnostics;

namespace MyMvcTaskManager.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            var myTask = new TaskModel { Id = 1, Title = "تعلم برمجة ASP.NET", IsCompleted = false };
            return View(myTask);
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
    }
}
