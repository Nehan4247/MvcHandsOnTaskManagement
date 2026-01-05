using DAL.Interfaces;
using DAL.Models;
using Microsoft.AspNetCore.Mvc;
using MvcHandsOnTaskManagement.Models;
using System.Reflection.Metadata.Ecma335;

namespace MvcHandsOnTaskManagement.Controllers
{
    public class UserController : Controller
    {
        public readonly IRepository _rep;
        public UserController(IRepository rep)
        {
            _rep = rep;
        }

        [HttpGet]
        public async Task<IActionResult> RegisterUser()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> RegisterUser(MvcHandsOnTaskManagement.Models.User user)
        {
            if (user == null) { return BadRequest(); }
            DAL.Models.User user1 = new DAL.Models.User()
            {
                UserName = user.UserName,
                Email = user.Email,
                Password = user.Password,
            };
            await _rep.RegisterUser(user1);
            return RedirectToAction("Login");
        }

        [HttpGet]
        public async Task<IActionResult> UpdatePassword()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> UpdatePassword(int UserId, string Password)
        {
            var userdata = await _rep.GetUserDataById(UserId);

            if (userdata == null) {
                TempData["Data"] = "Invalid User";
                return BadRequest(); 
            }
            var x = _rep.ValidateUser(userdata.Email, Password);
            
            await _rep.UpdatePassword(UserId, Password);
            return View();
        }
        [HttpGet]
        public async Task<IActionResult> Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginModel obj)
        {
            if(obj == null) { return BadRequest(); }
          
            if (ModelState.IsValid)
            {
                bool isValiduser = await _rep.ValidateUser(obj.Email, obj.Password);
                int? x = await _rep.GetUserIdByEmail(obj.Email);
                TempData["check"]= x.ToString();
                int userId = x.Value;

                if (isValiduser)
                {
                    
                    if (obj.Email == "admin@yahoo.com" && obj.Password == "admin")
                    {
                        return RedirectToAction("AdminHomePage");
                    }
                    else
                    {
                        if (ModelState.IsValid)
                        {
                            HttpContext.Session.SetInt32("userId", userId);
                            return RedirectToAction("UserHomepage");
                        }
                        else
                        {
                            ModelState.AddModelError(string.Empty, "Invalid login attempt.");
                        }
                    }
                }
                
            }
            
            
            return View();

        }
        [HttpGet]
        public async Task<IActionResult> UserHomepage()
        {
            return View();
        }
        [HttpGet]
        public async Task<IActionResult> AdminHomePage()
        {
            return View();
        }
        [HttpGet]
        public async Task<IActionResult> Logout()
        {
            return RedirectToAction("Login");
        }

        [HttpGet]
        public async Task<IActionResult> TaskList()
        {
            int? AssignedUserId = HttpContext.Session.GetInt32("userId");
            TempData["Assingneduserid"] = AssignedUserId;
            if (AssignedUserId == null)
            {

                return RedirectToAction("UserHomepage");
            }
            var users = await _rep.GetAllUsersTaskById(AssignedUserId.Value);
            return View(users);
        }

        [HttpGet]
        public async Task<IActionResult> UpdateStatus(int taskId)
        {
            var x =await _rep.GetUsersTaskById(taskId);
            return View(x);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateStatus(DAL.Models.UsersTask obj)
        {
            if (obj == null) return BadRequest();
            
            await _rep.UpdateStatus(obj.TaskId, obj.Status);
            return RedirectToAction("TaskList");
        }
    }
}
