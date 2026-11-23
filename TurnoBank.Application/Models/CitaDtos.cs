using TurnoBank.Domain.Enums;

namespace TurnoBank.Application.Models;

public static class CitaReglas
{
    public const int FranjaMinutos = 20;
    public const int AntelacionMinimaHoras = 1;
    public const int AntelacionMaximaDias = 30;
    public const int MaxCitasActivas = 3;
    public const int CancelacionHorasMinimas = 2;
    public const int ToleranciaMinutos = 10;
    public static readonly TimeSpan Apertura = new(8, 0, 0);
    public static readonly TimeSpan Cierre = new(16, 0, 0);
}

public class OpcionDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
}

public class CitaDto
{
    public int Id { get; set; }
    public string Sucursal { get; set; } = string.Empty;
    public string Servicio { get; set; } = string.Empty;
    public DateTime FechaHora { get; set; }
    public EstadoCita Estado { get; set; }
    public bool PuedeCancelar { get; set; }
    public string? TurnoNumero { get; set; }
}

public class ResultadoCita
{
    public bool Exito { get; set; }
    public string? Mensaje { get; set; }

    public static ResultadoCita Ok(string mensaje) => new() { Exito = true, Mensaje = mensaje };
    public static ResultadoCita Error(string mensaje) => new() { Exito = false, Mensaje = mensaje };
}