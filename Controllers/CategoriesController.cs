using Microsoft.AspNetCore.Mvc;
using session1.Data;
using session1.Migrations;

namespace session1.Controllers
{
    public class CategoriesController : Controller
    {
        ApplicationDbContext context = new ApplicationDbContext();

       public ViewResult Index()
        {
             var categories = context.Categories.ToList();
            return View("Index", categories);
        }

        public ViewResult Detailes(int id) {
            var category = context.Categories.Find(id);

            return View("Detailes", category);
        }
    }
}
