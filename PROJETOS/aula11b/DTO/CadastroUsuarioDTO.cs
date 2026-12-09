using System.ComponentModel.DataAnnotations;

namespace aula11b.DTO;

public class CadastroUsuarioDTO
{
    [Required, StringLength(70)]
    public string Localizacao { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(50)]
    public string Email { get; set; } = string.Empty;

    [Range(1, 120)]
    public int Idade { get; set; }

    [Required, StringLength(30)]
    public string Nome { get; set; } = string.Empty;

    [Required, StringLength(15)]
    public string Telefone { get; set; } = string.Empty;

    [Required, StringLength(14)]
    public string Cpf { get; set; } = string.Empty;

    [Required, MinLength(8), StringLength(100)]
    public string Senha { get; set; } = string.Empty;
}
