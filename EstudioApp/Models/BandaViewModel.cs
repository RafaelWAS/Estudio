namespace EstudioApp.Models;

public class BandaViewModel
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public int AnoFormacao { get; set; }
    public int ClienteId { get; set; }
    public string ClienteNome { get; set; } = string.Empty;
    public int EstiloMusicalId { get; set; }
    public string EstiloMusicalNome { get; set; } = string.Empty;
}
