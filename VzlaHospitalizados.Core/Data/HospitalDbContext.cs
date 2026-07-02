using Microsoft.EntityFrameworkCore;
using VzlaHospitalizados.Core.Models;

namespace VzlaHospitalizados.Core.Data;

public class HospitalDbContext : DbContext
{
    public HospitalDbContext(DbContextOptions<HospitalDbContext> options) : base(options)
    {
    }

    public DbSet<PacienteHospitalizado> Pacientes { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Garantizar que la Cédula sea ÚNICA a nivel de Base de Datos (Clave de negocio)
        modelBuilder.Entity<PacienteHospitalizado>()
            .HasIndex(p => p.Cedula)
            .IsUnique();
    }
}