using Microsoft.AspNetCore.Mvc;

namespace RollPlayREST.Controllers
{
    public class AuthController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
