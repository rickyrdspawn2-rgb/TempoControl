using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

public class EmpleadoRepository : IRepository<Empleado>
{
    private readonly TempoControlDbContext _context;

    public EmpleadoRepository(TempoControlDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Empleado>> GetAllAsync()
    {
        
        return await _context.Empleados
            .Where(e => e.Activo) 
            .Include(e => e.RegistrosFichaje)
            .ToListAsync();
    }

    public async Task<Empleado> GetByIdAsync(string id)
    {
        
        return await _context.Empleados
            .Where(e => e.Activo) 
            .Include(e => e.RegistrosFichaje)
            .FirstOrDefaultAsync(e => e.Id == id);
    }

    public async Task CreateAsync(Empleado entity)
    {
        await _context.Empleados.AddAsync(entity);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Empleado entity)
    {
        entity.FechaModificacion = System.DateTime.UtcNow;
        _context.Entry(entity).State = EntityState.Modified;
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(string id)
    {
        
        var empleado = await _context.Empleados
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(e => e.Id == id);

        if (empleado != null)
        {
            empleado.Activo = false;
            await UpdateAsync(empleado);
        }
    }
}