using Microsoft.AspNetCore.Mvc;

namespace session1.Controllers
{
    public class UsersController : Controller
    {
        public ViewResult GetAll()
        {
            var Name = "haneen";
            List<string> users = new List<string>()
            {
                "ss","ddd","fff"
            };

            return View("Index", users);
        }
        public ViewResult Create()
        {
            return View("Index1");
        }     
    }
}
