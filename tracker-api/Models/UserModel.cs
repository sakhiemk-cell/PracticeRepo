using System.ComponentModel.DataAnnotations;

namespace TrackerApi.Models
{
    public class UserModel
    {
        [Key]
        public Guid UserId { get; set; }
        public required string Email { get; set; }
        public required string Password { get; set; }
    }
}
