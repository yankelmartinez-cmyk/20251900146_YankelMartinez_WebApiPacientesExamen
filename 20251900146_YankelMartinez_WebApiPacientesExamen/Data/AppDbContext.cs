using Microsoft.EntityFrameworkCore;
using _20251900146_YankelMartinez_WebApiPacientesExamen.Models;

namespace _20251900146_YankelMartinez_WebApiPacientesExamen.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options) { }

        public DbSet<Paciente> Pacientes => Set<Paciente>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Paciente>(entity =>
            {
                entity.ToTable("Pacientes");
                entity.HasKey(x => x.Id);

                entity.Property(x => x.Id)
                    .HasColumnName("Id")
                    .HasColumnType("INT");

                entity.Property(x => x.NombreCompleto)
                    .HasColumnName("NombreCompleto")
                    .HasColumnType("VARCHAR(500)");

                entity.Property(x => x.NumeroIdentidad)
                    .HasColumnName("NumeroIdentidad")
                    .HasColumnType("VARCHAR(20)");

                entity.Property(x => x.FechaNacimiento)
                    .HasColumnName("FechaNacimiento")
                    .HasColumnType("DATETIME");

                entity.Property(x => x.Telefono)
                    .HasColumnName("Telefono")
                    .HasColumnType("VARCHAR(10)");

                entity.Property(x => x.Activo)
                    .HasColumnName("Activo")
                    .HasColumnType("BIT")
                    .HasDefaultValue(true);
            });
        }
    }
}