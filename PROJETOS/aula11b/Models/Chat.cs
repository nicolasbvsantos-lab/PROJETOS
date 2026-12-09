namespace aula11b.Models;

public class Chat
{
    public int id_chat { get; set; }

    public string mensagem { get; set; } = string.Empty;

    public string remetente { get; set; } = string.Empty;

    public DateTime data_envio { get; set; }

    public bool lida { get; set; }

    public int id_usuario { get; set; }

    public int id_abrigo { get; set; }

    public int? id_animal { get; set; }

    public Usuario Usuario { get; set; } = null!;

    public Abrigo Abrigo { get; set; } = null!;

    public Animal? Animal { get; set; }
}
