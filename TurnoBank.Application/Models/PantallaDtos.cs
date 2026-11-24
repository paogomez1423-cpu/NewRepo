namespace TurnoBank.Application.Models;

public class LlamadoDto
{
    public string Numero { get; set; } = string.Empty;
    public string Ventanilla { get; set; } = string.Empty;
    public string Servicio { get; set; } = string.Empty;
    public string Estado { get; set; } = string.Empty;
    public int Llamados { get; set; }
}

public class PantallaDto
{
    public string Sucursal { get; set; } = string.Empty;
    public List<LlamadoDto> Llamados { get; set; } = new();
    public List<string> Siguientes { get; set; } = new();
    public int TotalEnEspera { get; set; }
}