using Canducci.SelectList.Extensions;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using WebAppSelectList.Models;

namespace WebAppSelectList.Controllers
{
    public class HomeController(DatabaseCtx ctx) : Controller
    {
        public IActionResult Index()
        {
            ViewBag.Sources = ctx.Sources.ToSelectList(a => a.Id, a => a.Text);
            ViewBag.Multiples = ctx.Sources.ToMultiSelectList(a => a.Id, a => a.Text, new[] { 1, 2, 3, 4, 5, 6 });
            return View();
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
