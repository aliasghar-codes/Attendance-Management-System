using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace AMS.Models
{
    [Table("signup")]
    public class SignupModel
    {
        [Key]
        public int Id { get; set; } 

        [Required]
        public required string Username { get; set; }

        [Required]
        public required string Email { get; set; }

        [Required]
        public required string Password { get; set; }

    }
}