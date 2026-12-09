namespace aula11b.Models;

public class Usuario
{
    public int id_usuario { get; set; }

    public string localizacao_usua { get; set; } = string.Empty;

    public string email { get; set; } = string.Empty;

    public int idade_usua { get; set; }

    public string nome_usua { get; set; } = string.Empty;

    public string telefone_usua { get; set; } = string.Empty;

    public string cpf { get; set; } = string.Empty;

    public string? senha { get; set; }

    public ICollection<Preferencias_Usuario> Preferencias { get; set; } = new List<Preferencias_Usuario>();

    public ICollection<Chat> Chats { get; set; } = new List<Chat>();
}
