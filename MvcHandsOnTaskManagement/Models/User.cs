using System.ComponentModel.DataAnnotations;

namespace MvcHandsOnTaskManagement.Models
{
    public class User
    {
        [Key]
        public int UserId { get; set; }
        [Required]
        public string? UserName { get; set; }
        [Required]
        [StringLength(20,MinimumLength =20)]
        public string? Password { get; set; }
        [Required]
        [EmailAddress]
        public string? Email { get; set; }

        List<UsersTask>? AssignedTasks { get; set; }
    }
}
