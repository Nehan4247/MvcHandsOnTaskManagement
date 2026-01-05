using DAL.Interfaces;
using DAL.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using MvcHandsOnTaskManagement.Models;

namespace MvcHandsOnTaskManagement.Controllers
{
    public class TaskingController : Controller
    {
        public readonly IRepository _rep;
        public TaskingController(IRepository obj)
        {
            _rep= obj;
        }

        [HttpGet]
        public async Task<IActionResult> AddTask()
        {
            ViewBag.UsersList = new SelectList(await _rep.GetAllUsers(),"UserId","UserName");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> AddTask(DAL.Models.UsersTask task) 
        {
            if (ModelState.IsValid)
            {
                await _rep.AddTask(task);
                return RedirectToAction("AddTask");
            }
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> TaskList()
        { 
            var tasks = await _rep.GetAllTasks();
            return View(tasks);
        }
        
        [HttpGet]
        public async Task<IActionResult> GetTasksByStatus()
        {
           
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> GetTasksByStatus(StatusModel obj)
        {
            //var status = Request.Form["Status"].ToString();
            ViewBag.taskList = _rep.GetTasksByStatus(obj.Status);
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> UpdateTask(int taskId)
        {
            var x = await _rep.GetUsersTaskById(taskId);
            ViewBag.UsersList = new SelectList(await _rep.GetAllUsers(), "UserId", "UserName");
            return View(x);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateTask(DAL.Models.UsersTask obj)
        {
            if (obj == null) return BadRequest();
            await _rep.UpdateTask(obj);
            return RedirectToAction("TaskList");
        }

        [HttpGet]
        public async Task<IActionResult> SearchTask()
        {
            ViewBag.tasks = await _rep.GetAllTasks();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> SearchTask(string Title)
        {
            if(Title==null) return BadRequest();
            var tasks = await _rep.GetAllTasksByTitle(Title);
            return View(tasks);
        }

    }
}
