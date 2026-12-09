using System.ComponentModel.DataAnnotations;

namespace aula11b.DTO
{
    public class LoginDTO
    {
        [Required, EmailAddress, StringLength(50)]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string Senha { get; set; } = string.Empty;
    }
}