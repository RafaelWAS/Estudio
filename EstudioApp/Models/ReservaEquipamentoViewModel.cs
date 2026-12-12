namespace EstudioApp.Models;

public class ReservaEquipamentoViewModel
{
    public int Id { get; set; }
    public int ReservaId { get; set; }
    public int EquipamentoId { get; set; }
    public string EquipamentoNome { get; set; } = string.Empty;
    public int Quantidade { get; set; }
    public decimal Subtotal { get; set; }
}
