using Microsoft.EntityFrameworkCore;
using MiniBanco.Models;

namespace MiniBanco.Data
{
    public class BancoContext : DbContext
    {
        public BancoContext(DbContextOptions<BancoContext> options) : base(options)
        {
        }

        // DbSet representa cada tabla de tu base de datos (PLURAL)
        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Cuenta> Cuentas { get; set; }
        public DbSet<Transaccion> Transacciones { get; set; }
        public DbSet<Empleado> Empleados { get; set; }
        public DbSet<Rol> Roles { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer("Server=MANRIV\\SQLEXPRESS;Database=MiniBanco;Trusted_Connection=True;TrustServerCertificate=True;");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Configurar claves primarias
            modelBuilder.Entity<Cliente>().HasKey(c => c.IdCliente);
            modelBuilder.Entity<Cuenta>().HasKey(c => c.IdCuenta);
            modelBuilder.Entity<Transaccion>().HasKey(t => t.IdTransaccion);
            modelBuilder.Entity<Empleado>().HasKey(e => e.IdEmpleado);
            modelBuilder.Entity<Rol>().HasKey(r => r.IdRol);

            // Configurar nombres de tablas (PLURAL) para que coincidan con la BD
            modelBuilder.Entity<Cliente>().ToTable("Clientes", schema: "dbo");
            modelBuilder.Entity<Cuenta>().ToTable("Cuentas", schema: "dbo");
            modelBuilder.Entity<Transaccion>().ToTable("Transacciones", schema: "dbo");
            modelBuilder.Entity<Empleado>().ToTable("Empleados", schema: "dbo");
            modelBuilder.Entity<Rol>().ToTable("Roles", schema: "dbo");

            // Configuración de relaciones
            modelBuilder.Entity<Cliente>()
                .HasMany(c => c.Cuentas)
                .WithOne(cu => cu.Cliente)
                .HasForeignKey(cu => cu.IdCliente)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Cuenta>()
                .HasMany(c => c.Transacciones)
                .WithOne(t => t.Cuenta)
                .HasForeignKey(t => t.IdCuenta)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Rol>()
                .HasMany(r => r.Empleados)
                .WithOne(e => e.Rol)
                .HasForeignKey(e => e.IdRol)
                .OnDelete(DeleteBehavior.Restrict);

            base.OnModelCreating(modelBuilder);
        }
    }
}