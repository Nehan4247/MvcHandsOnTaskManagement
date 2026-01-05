using DAL.Interfaces;
using DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repos
{
    public class Repository : IRepository
    {
        public readonly AppDatabase _db;

        public Repository(AppDatabase obj)
        {
            _db = obj;
        }
        
        public async Task<bool> ValidateUser(string email, string password)
        {
            var x = _db.users.Any(x=> x.Email== email && x.Password==password);
            return x;
        }

        public async Task<User> GetUserDataById(int userId)
        {
            var x =  _db.users.Find(userId);
            return x;
        }
        public async Task<bool> RegisterUser(User user)
        {
            var existingUser = await _db.users
                .FirstOrDefaultAsync(u =>
                    u.UserName == user.UserName ||
                    u.Email == user.Email);

            if (existingUser != null)
                return false;

            await _db.users.AddAsync(user);
            await _db.SaveChangesAsync();
            return true;
        }


        public async Task<bool> UpdatePassword(int userId, string password)
        {
            var user = await _db.users.FindAsync(userId);
            if (user == null) { return false; }

            user.Password = password;
            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<List<UsersTask>> GetAllTasks()
        {
            return await _db.tasks.Include(x=>x.AssignedUser).ToListAsync();
        }

        public async Task<bool> AddTask(UsersTask task)
        {
            if (task == null) return false;

            await _db.tasks.AddAsync(task);
            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UpdateStatus(int taskId, string Status)
        {
            var x = await _db.tasks.FindAsync(taskId);
            if(x == null) return false;
            x.Status = Status;
            await _db.SaveChangesAsync();
            return true;
        }
        public async Task<bool> UpdateTask(UsersTask obj)
        {
            var x = await _db.tasks.FindAsync(obj.TaskId);
            if (x == null) return false;
            x.Title = obj.Title;
            x.Status = obj.Status;
            x.Duedate = obj.Duedate;
            x.AssignedUserId = obj.AssignedUserId;
            x.Description = obj.Description;
            
            await _db.SaveChangesAsync();
            return true;
        }
        public async Task<bool> DeleteTask(int taskId)
        {
            var x = await _db.tasks.FindAsync(taskId);
            if(x == null) return false;
            _db.tasks.Remove(x);
            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<List<UsersTask>> GetAllUsersTaskById(int UserId)
        {
            var usertasks = await _db.tasks
                                        .Include(x=>x.AssignedUser)
                                        .Where(x=> x.AssignedUserId == UserId).ToListAsync();
            return usertasks;
        }

        public async Task<int> GetUserIdByEmail(string email)
        {
            return await _db.users.Where(x=> x.Email == email).Select(x=> x.UserId).FirstOrDefaultAsync();
        }

        public async Task<List<User>> GetAllUsers()
        {
            return await _db.users.ToListAsync();
        }

       

        public  async Task<List<UsersTask>> GetTasksByStatus(string status)
        {
            return  (from s in _db.tasks.
                     Include(x=>x.AssignedUser) where 
                     s.Status==status select s).ToList();
        }

        public async Task<UsersTask> GetUsersTaskById(int taskId)
        {
            var x = await _db.tasks.Include(t=>t.AssignedUser).FirstOrDefaultAsync(t=>t.TaskId == taskId);
            return x;
        }

        public async Task<List<UsersTask>> GetAllTasksByTitle(string Title)
        {
            return _db.tasks
                .Include(t=>t.AssignedUser)
                           .Where(t => t.Title.Contains(Title))
                           .ToList();
        }

        
    }
}
