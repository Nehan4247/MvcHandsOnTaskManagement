using Microsoft.AspNetCore.Mvc;
using MvcHandsOnTaskManagement.Models;

namespace MvcHandsOnTaskManagement.Controllers
{
    public class TempController : Controller
    {
        [HttpGet]
        public async Task<IActionResult> Login()
        {
            return View();
        }

        
        [HttpPost,ActionName("Login")]
        public IActionResult LoginPost(LoginModel obj)
        {
            //var u = Request.Form["Username"];
            //var p = Request.Form["Password"];
            TempData["Username"] = obj.Email;
            TempData["Password"] = obj.Password;
            return View();
        }

    }
}
