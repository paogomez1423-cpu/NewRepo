namespace TurnoBank.Application.Models;

public record SucursalDto(int Id, string Nombre, string Direccion);

public record ServicioDto(int Id, string Nombre, string Prefijo, int DuracionEstimadaMinutos);