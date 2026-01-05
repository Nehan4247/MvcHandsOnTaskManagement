using DAL.Models;
using System.ComponentModel.DataAnnotations;

namespace MvcHandsOnTaskManagement.Models
{
    public class UsersTask
    {
        [Key]
        public int TaskId { get; set; }

        [Required]
        [StringLength(20,MinimumLength =4)]
        public string? Title { get; set; }
        [Required]
        [StringLength(100)]
        public string? Description { get; set; }
        [Required]
        public DateTime? Duedate { get; set; }
        [Required]
        public string? Status { get; set; }
        [Required]
        public int? AssignedUserId { get; set; }

        public User? AssignedUser { get; set; }

    }
}
