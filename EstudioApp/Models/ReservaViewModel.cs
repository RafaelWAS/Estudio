namespace EstudioApp.Models;

public class ReservaViewModel
{
    public int Id { get; set; }
    public int BandaId { get; set; }
    public string BandaNome { get; set; } = string.Empty;
    public int SalaEstudioId { get; set; }
    public string SalaEstudioNome { get; set; } = string.Empty;
    public DateTime Data { get; set; }
    public TimeSpan HoraInicio { get; set; }
    public TimeSpan HoraFim { get; set; }
    public decimal ValorTotal { get; set; }
}
