using Lesson_3._6.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Lesson_3._6.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View(new Book());
        }

        [HttpPost]
        public IActionResult Index(Book book)
        {
            if (!ModelState.IsValid)
            {
                return View(book);
            }

            // Process the book here (save to database, etc.)
            ViewBag.Message = "Sách đã được thêm thành công!";
            return View(new Book());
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
