using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace TrackerApi.Models
{  
    public class UserRoleModel
    {
        [Key]
        public Guid UserId { get; set; }
        public required string Permission { get; set; }
    }
}
