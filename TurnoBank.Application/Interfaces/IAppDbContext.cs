using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using TurnoBank.Domain.Entities;

namespace TurnoBank.Application.Interfaces;

public interface IAppDbContext
{
    DbSet<Sucursal> Sucursales { get; }
    DbSet<Servicio> Servicios { get; }
    DbSet<SucursalServicio> SucursalServicios { get; }
    DbSet<Ventanilla> Ventanillas { get; }
    DbSet<VentanillaServicio> VentanillaServicios { get; }
    DbSet<Empleado> Empleados { get; }
    DbSet<AsignacionEmpleadoVentanilla> AsignacionesEmpleado { get; }
    DbSet<Cliente> Clientes { get; }
    DbSet<Cita> Citas { get; }
    DbSet<Turno> Turnos { get; }
    DbSet<ContadorTurno> ContadoresTurno { get; }
    DbSet<HistorialTurno> HistorialTurnos { get; }
    DbSet<ParametroSistema> Parametros { get; }

    Task<int> SaveChangesAsync(CancellationToken ct = default);
    Task<IDbContextTransaction> BeginTransactionAsync(CancellationToken ct = default);
    void LimpiarCambios();
}