namespace EstudioApp.Models;

public class EquipamentoViewModel
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Marca { get; set; } = string.Empty;
    public decimal ValorLocacao { get; set; }
    public string Status { get; set; } = string.Empty;
}
