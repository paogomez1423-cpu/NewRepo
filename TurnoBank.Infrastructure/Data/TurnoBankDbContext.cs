using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using TurnoBank.Application.Interfaces;
using TurnoBank.Domain.Entities;

namespace TurnoBank.Infrastructure.Data;

public class TurnoBankDbContext : IdentityDbContext<ApplicationUser>, IAppDbContext
{
    public TurnoBankDbContext(DbContextOptions<TurnoBankDbContext> options)
        : base(options) { }

    public Task<IDbContextTransaction> BeginTransactionAsync(CancellationToken ct = default)
        => Database.BeginTransactionAsync(ct);

    public void LimpiarCambios() => ChangeTracker.Clear();

    public DbSet<Sucursal> Sucursales => Set<Sucursal>();
    public DbSet<Servicio> Servicios => Set<Servicio>();
    public DbSet<SucursalServicio> SucursalServicios => Set<SucursalServicio>();
    public DbSet<Ventanilla> Ventanillas => Set<Ventanilla>();
    public DbSet<VentanillaServicio> VentanillaServicios => Set<VentanillaServicio>();
    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Empleado> Empleados => Set<Empleado>();
    public DbSet<AsignacionEmpleadoVentanilla> AsignacionesEmpleado => Set<AsignacionEmpleadoVentanilla>();
    public DbSet<Turno> Turnos => Set<Turno>();
    public DbSet<Cita> Citas => Set<Cita>();
    public DbSet<HistorialTurno> HistorialTurnos => Set<HistorialTurno>();
    public DbSet<ContadorTurno> ContadoresTurno => Set<ContadorTurno>();
    public DbSet<ParametroSistema> Parametros => Set<ParametroSistema>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        base.OnModelCreating(b);

        b.Entity<Sucursal>().Property(x => x.Nombre).HasMaxLength(100);
        b.Entity<Servicio>().Property(x => x.Nombre).HasMaxLength(100);
        b.Entity<Servicio>().Property(x => x.Prefijo).HasMaxLength(3);
        b.Entity<Servicio>().HasIndex(x => x.Prefijo).IsUnique();

        b.Entity<SucursalServicio>().HasKey(x => new { x.SucursalId, x.ServicioId });
        b.Entity<VentanillaServicio>().HasKey(x => new { x.VentanillaId, x.ServicioId });
        b.Entity<ContadorTurno>().HasKey(x => new { x.SucursalId, x.ServicioId, x.Fecha });
        b.Entity<ParametroSistema>().HasKey(x => x.Clave);

        b.Entity<ContadorTurno>().Property(x => x.RowVersion).IsRowVersion();
        b.Entity<Turno>().Property(x => x.RowVersion).IsRowVersion();
        b.Entity<Cita>().Property(x => x.RowVersion).IsRowVersion();

        b.Entity<Turno>().Property(x => x.Numero).HasMaxLength(10);
        b.Entity<Turno>().Property(x => x.CedulaCliente).HasMaxLength(20);
        b.Entity<Turno>().Property(x => x.TelefonoCliente).HasMaxLength(20);

        // Sin números de turno repetidos por sucursal, servicio y día
        b.Entity<Turno>()
            .HasIndex(x => new { x.SucursalId, x.ServicioId, x.Fecha, x.Consecutivo })
            .IsUnique();

        // Un cliente no puede tener dos turnos activos del mismo servicio y sucursal
        b.Entity<Turno>()
            .HasIndex(x => new { x.ClienteId, x.SucursalId, x.ServicioId })
            .IsUnique()
            .HasFilter("[ClienteId] IS NOT NULL AND [Estado] IN (0, 1, 2)");

        // Consulta de la fila por sucursal, servicio y estado
        b.Entity<Turno>()
            .HasIndex(x => new { x.SucursalId, x.ServicioId, x.Estado, x.FechaCreacion });

        b.Entity<Cita>().HasIndex(x => new { x.ClienteId, x.FechaHora });
        b.Entity<Cita>().HasIndex(x => new { x.SucursalId, x.ServicioId, x.FechaHora });

        b.Entity<Cliente>().Property(x => x.Nombre).HasMaxLength(150);
        b.Entity<Cliente>().Property(x => x.Cedula).HasMaxLength(20);
        b.Entity<Cliente>().HasIndex(x => x.Cedula);
        b.Entity<Cliente>().HasIndex(x => x.UsuarioId)
            .IsUnique()
            .HasFilter("[UsuarioId] IS NOT NULL");

        // Evita rutas de borrado en cascada en nuestras tablas
        foreach (var fk in b.Model.GetEntityTypes()
            .Where(e => e.ClrType.Namespace == "TurnoBank.Domain.Entities")
            .SelectMany(e => e.GetForeignKeys()))
        {
            fk.DeleteBehavior = DeleteBehavior.Restrict;
        }

        b.Entity<ParametroSistema>().HasData(
            new ParametroSistema { Clave = "CancelacionHorasMinimas", Valor = "2", Descripcion = "Horas mínimas de antelación para cancelar una cita" },
            new ParametroSistema { Clave = "FranjaCitaMinutos", Valor = "20", Descripcion = "Duración por defecto de cada franja de cita" },
            new ParametroSistema { Clave = "ReservaAntelacionMinimaHoras", Valor = "1", Descripcion = "Antelación mínima para reservar una cita" },
            new ParametroSistema { Clave = "ReservaAntelacionMaximaDias", Valor = "30", Descripcion = "Antelación máxima para reservar una cita" },
            new ParametroSistema { Clave = "ToleranciaCitaMinutos", Valor = "10", Descripcion = "Minutos de tolerancia tras la hora de la cita" },
            new ParametroSistema { Clave = "MaxCitasActivasPorCliente", Valor = "3", Descripcion = "Citas activas permitidas por cliente" },
            new ParametroSistema { Clave = "MaxLlamadosAusencia", Valor = "2", Descripcion = "Llamados antes de marcar un turno como ausente" },
            new ParametroSistema { Clave = "MinutosEntreLlamados", Valor = "2", Descripcion = "Minutos de espera entre llamados" }
        );
    }
}
