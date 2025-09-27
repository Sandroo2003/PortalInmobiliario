public enum EstadoVisita { Solicitada, Confirmada, Cancelada }

public class Visita
{
    public int Id { get; set; }
    public int InmuebleId { get; set; }
    public string UsuarioId { get; set; }
    public DateTime FechaInicio { get; set; }
    public DateTime FechaFin { get; set; }
    public EstadoVisita Estado { get; set; }
    public string Notas { get; set; }

    public Inmueble Inmueble { get; set; }
}
