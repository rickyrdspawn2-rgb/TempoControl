using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

public class RegistroFichajeRepository : IRepository<RegistroFichaje>
{
    private readonly TempoControlDbContext _context;

    public RegistroFichajeRepository(TempoControlDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<RegistroFichaje>> GetAllAsync()
    {
        return await _context.RegistrosFichaje
            .Include(r => r.Empleado)
            .ToListAsync();
    }

    public async Task<RegistroFichaje> GetByIdAsync(string id)
    {
        return await _context.RegistrosFichaje
            .Include(r => r.Empleado)
            .FirstOrDefaultAsync(r => r.Id == id);
    }

    public async Task CreateAsync(RegistroFichaje entity)
    {
        await _context.RegistrosFichaje.AddAsync(entity);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(RegistroFichaje entity)
    {
        entity.FechaModificacion = System.DateTime.UtcNow;
        _context.Entry(entity).State = EntityState.Modified;
        await _context.SaveChangesAsync();
    }

    public Task DeleteAsync(string id)
    {
        return Task.CompletedTask;
    }
}