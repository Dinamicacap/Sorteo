using Microsoft.EntityFrameworkCore;
using SistemaRifa.Models;

namespace SistemaRifa.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Configuracion> Configuracion { get; set; }

        public DbSet<Reserva> Reservas { get; set; }

        public DbSet<Cliente> Clientes { get; set; }

        public DbSet<MedioPago> MediosPago { get; set; }

        public DbSet<ConfiguracionPago> ConfiguracionPagos { get; set; }

        public DbSet<MensajeWhatsapp> MensajesWhatsapp { get; set; }

        // ==========================
        // TABLA GANADORES
        // ==========================
        public DbSet<Ganador> Ganadores { get; set; }

        // ==========================
        // TABLA PAGOS
        // ==========================
        public DbSet<Pago> Pagos { get; set; }

        // ==========================
        // TABLA DETALLE PAGOS
        // ==========================
        public DbSet<DetallePago> DetallePagos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Configuracion>()
                .Property(c => c.Premio1)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Configuracion>()
                .Property(c => c.Premio2)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Configuracion>()
                .Property(c => c.Premio3)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Configuracion>()
                .Property(c => c.ValorBoleta)
                .HasPrecision(18, 2);

            // ==========================
            // PRECISIÓN PARA PAGOS
            // ==========================
            modelBuilder.Entity<Pago>()
                .Property(p => p.Valor)
                .HasPrecision(18, 2);

            // ==========================
            // PRECISIÓN PARA DETALLE PAGOS
            // ==========================
            modelBuilder.Entity<DetallePago>()
                .Property(d => d.Valor)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Ganador>()
                .Property(g => g.ValorPremio)
                .HasPrecision(18, 2);
        }
    }
}