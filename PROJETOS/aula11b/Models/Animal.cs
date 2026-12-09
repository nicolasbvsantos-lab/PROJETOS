namespace aula11b.Models;

public class Animal
{
    public int id_animal { get; set; }

    public string raca { get; set; } = string.Empty;

    public string cor_ani { get; set; } = string.Empty;

    public string? nome_animal { get; set; }

    public int idade_ani { get; set; }

    public bool carteira_de_vacinacao_ani { get; set; }

    public decimal peso_ani { get; set; }

    public decimal tamanho_ani { get; set; }

    public string doenca_cronica_ani { get; set; } = string.Empty;

    public int id_abrigo { get; set; }

    public Abrigo Abrigo { get; set; } = null!;

    public ICollection<Chat> Chats { get; set; } = new List<Chat>();
}
