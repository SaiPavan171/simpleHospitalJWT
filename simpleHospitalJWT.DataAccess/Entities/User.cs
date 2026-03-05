using System.ComponentModel.DataAnnotations;

namespace simpleHospitalJWT.DataAccess.Entities
{
    public class User
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [StringLength(50)]
        public string? Name { get; set; }
        public string? PasswordHash { get; set; }
        [Required]
        public string? Role { get; set; }

    }
}
