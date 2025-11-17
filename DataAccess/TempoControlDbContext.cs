using Microsoft.EntityFrameworkCore;

public class TempoControlDbContext : DbContext
{
    public TempoControlDbContext(DbContextOptions<TempoControlDbContext> options)
        : base(options)
    {
    }

    public DbSet<Empleado> Empleados { get; set; }
    public DbSet<RegistroFichaje> RegistrosFichaje { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        
        modelBuilder.Entity<RegistroFichaje>()
            .HasOne(r => r.Empleado)
            .WithMany(e => e.RegistrosFichaje)
            .HasForeignKey(r => r.EmpleadoId);

        
    }
}