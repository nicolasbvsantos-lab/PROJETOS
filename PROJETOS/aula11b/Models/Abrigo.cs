namespace aula11b.Models;

public class Abrigo
{
    public int id_abrigo { get; set; }

    public string localizacao_abrigo { get; set; } = string.Empty;

    public string nome_abrigo { get; set; } = string.Empty;

    public ICollection<Animal> Animais { get; set; } = new List<Animal>();

    public ICollection<Chat> Chats { get; set; } = new List<Chat>();
}
