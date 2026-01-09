using Microsoft.EntityFrameworkCore;
using TarjetasAPI.Domain.Entities;

namespace TarjetasAPI.Infrastructure;

public class TarjetasDbContext : DbContext
{
    public TarjetasDbContext(DbContextOptions<TarjetasDbContext> options) : base(options)
    {
    }

    public DbSet<Cliente> Clientes { get; set; }
    public DbSet<InfoTarjeta> InfoTarjetas { get; set; }
    public DbSet<ClienteTarjeta> ClienteTarjetas { get; set; }
    public DbSet<EstadoTarjeta> EstadoTarjetas { get; set; }
    public DbSet<HistorialTarjeta> HistorialTarjetas { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Cliente>(entity =>
        {
            entity.ToTable("CLIENTE");
            entity.HasKey(e => e.IdCliente);
            entity.Property(e => e.IdCliente).HasColumnName("ID_CLIENTE");
            entity.Property(e => e.NombreCliente).HasColumnName("NOMBRE_CLIENTE").HasMaxLength(60);
            entity.Property(e => e.Documento).HasColumnName("DOCUMENTO").HasMaxLength(15);
        });

        modelBuilder.Entity<EstadoTarjeta>(entity =>
        {
            entity.ToTable("ESTADO_TARJETA");
            entity.HasKey(e => e.IdEstado);
            entity.Property(e => e.IdEstado).HasColumnName("ID_ESTADO");
            entity.Property(e => e.NombreEstado).HasColumnName("NOMBRE_ESTADO").HasMaxLength(20);
            entity.Property(e => e.Activo).HasColumnName("ACTIVO");
        });

        modelBuilder.Entity<InfoTarjeta>(entity =>
        {
            entity.ToTable("INFO_TARJETA");
            entity.HasKey(e => e.IdTarjeta);
            entity.Property(e => e.IdTarjeta).HasColumnName("ID_TARJETA");
            entity.Property(e => e.NumeroTarjeta).HasColumnName("NUMERO_TARJETA").HasMaxLength(19);
            entity.Property(e => e.Vencimiento).HasColumnName("VENCIMIENTO");
            entity.Property(e => e.CodigoSeguridad).HasColumnName("CODIGO_SEGURIDAD").HasMaxLength(3);
            entity.Property(e => e.NombreEmbozado).HasColumnName("NOMBRE_EMBOZADO").HasMaxLength(24);
        });

        modelBuilder.Entity<ClienteTarjeta>(entity =>
        {
            entity.ToTable("CLIENTE_TARJETA");
            entity.HasKey(e => e.IdTarjeta);
            entity.Property(e => e.IdCliente).HasColumnName("ID_CLIENTE");
            entity.Property(e => e.IdTarjeta).HasColumnName("ID_TARJETA");
            entity.Property(e => e.IdEstadoActual).HasColumnName("ID_ESTADO_ACTUAL");

            entity.HasOne(d => d.Cliente)
                .WithMany(p => p.ClienteTarjetas)
                .HasForeignKey(d => d.IdCliente);

            entity.HasOne(d => d.InfoTarjeta)
                .WithOne(p => p.ClienteTarjeta)
                .HasForeignKey<ClienteTarjeta>(d => d.IdTarjeta);

            entity.HasOne(d => d.EstadoActual)
                .WithMany(p => p.ClienteTarjetas)
                .HasForeignKey(d => d.IdEstadoActual);
        });

        modelBuilder.Entity<HistorialTarjeta>(entity =>
        {
            entity.ToTable("HIST_TARJETA");
            entity.HasKey(e => e.IdHistorico);
            entity.Property(e => e.IdHistorico).HasColumnName("ID_HISTORICO");
            entity.Property(e => e.IdTarjeta).HasColumnName("ID_TARJETA");
            entity.Property(e => e.IdEstadoAnterior).HasColumnName("ID_ESTADO_ANTERIOR");
            entity.Property(e => e.IdEstadoNuevo).HasColumnName("ID_ESTADO_NUEVO");
            entity.Property(e => e.FechaCambio).HasColumnName("FECHA_CAMBIO");
            entity.Property(e => e.MotivoCambio).HasColumnName("MOTIVO_CAMBIO").HasMaxLength(100);

            entity.HasOne(d => d.InfoTarjeta)
                .WithMany(p => p.HistorialTarjetas)
                .HasForeignKey(d => d.IdTarjeta);

            entity.HasOne(d => d.EstadoAnterior)
                .WithMany(p => p.HistorialTarjetasAnterior)
                .HasForeignKey(d => d.IdEstadoAnterior)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne(d => d.EstadoNuevo)
                .WithMany(p => p.HistorialTarjetasNuevo)
                .HasForeignKey(d => d.IdEstadoNuevo)
                .OnDelete(DeleteBehavior.NoAction);
        });
    }
}
