using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Interfaces
{
    public interface IRepository
    {
        Task<bool> ValidateUser(string email, string password);
        Task<bool> RegisterUser(User user);
        Task<bool> UpdatePassword(int userId, string password);
        Task<List<UsersTask>> GetAllTasks();
        Task<bool> AddTask(UsersTask task);
        Task<bool> UpdateStatus(int taskId, string Status);
        Task<bool> UpdateTask(UsersTask obj);
        Task<bool> DeleteTask(int taskId);
        Task<User> GetUserDataById(int userId);
        Task<List<UsersTask>> GetAllUsersTaskById(int UserId);
        Task<int> GetUserIdByEmail(string email);
        Task<List<User>> GetAllUsers();
        Task<List<UsersTask>> GetTasksByStatus(string status);
        Task<UsersTask> GetUsersTaskById(int taskId);
        Task<List<UsersTask>> GetAllTasksByTitle(string Title);

    }

}
