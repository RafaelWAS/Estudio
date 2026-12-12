namespace EstudioApp.Models;

public class SalaEstudioViewModel
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public decimal ValorHora { get; set; }
    public int CapacidadeMusicos { get; set; }
}
