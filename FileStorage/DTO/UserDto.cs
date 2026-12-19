using System.ComponentModel.DataAnnotations;

namespace FileStorage.DTO
{
    public class UserDto
    {
        [Required]
        [MinLength(4)]
        [MaxLength(255)]
        public string username {  get; set; }

        [Required]
        [EmailAddress]
        public string email { get; set; }

        [Required]
        [MinLength(8)]
        public string password { get; set; }

    }
}
