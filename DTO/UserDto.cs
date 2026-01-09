using System.ComponentModel.DataAnnotations;

namespace JWTDemo.DTO
{
    public class UserDto
    {
        [Required, EmailAddress]
        public string Email { get; set; }

        [Required, MinLength(6), MaxLength(20)]
        public string Password { get; set; }
    }
}
