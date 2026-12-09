namespace aula11b.Models;

public class Preferencias_Usuario
{
    public int id_preferencia { get; set; }

    public string? cor_prep { get; set; }

    public decimal? tamanho_prep { get; set; }

    public decimal? peso_prep { get; set; }

    public int? idade_prep { get; set; }

    public int id_usuario { get; set; }

    public Usuario Usuario { get; set; } = null!;
}
