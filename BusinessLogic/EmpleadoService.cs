// Pegar en: BusinessLogic/EmpleadoService.cs
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System;

// Esta clase implementa la lógica de negocio para empleados
public class EmpleadoService : IEmpleadoService
{
    private readonly IRepository<Empleado> _empleadoRepo;
    private readonly IRepository<RegistroFichaje> _fichajeRepo;

    public EmpleadoService(IRepository<Empleado> empleadoRepo, IRepository<RegistroFichaje> fichajeRepo)
    {
        _empleadoRepo = empleadoRepo;
        _fichajeRepo = fichajeRepo;
    }

    public async Task CrearEmpleadoAsync(string nombre, string depto, string pos)
    {
        var empleado = new Empleado
        {
            NombreCompleto = nombre,
            Departamento = depto,
            Posicion = pos,
            Activo = true
        };
        await _empleadoRepo.CreateAsync(empleado);
    }

    public async Task DesactivarEmpleadoAsync(string id)
    {
        await _empleadoRepo.DeleteAsync(id); 
    }

    public async Task<Empleado> GetEmpleadoAsync(string id)
    {
        return await _empleadoRepo.GetByIdAsync(id);
    }

    public async Task<IEnumerable<Empleado>> GetAllEmpleadosAsync()
    {
        return await _empleadoRepo.GetAllAsync();
    }

    
    public async Task UpdateEmpleadoAsync(Empleado empleado)
    {
        
        await _empleadoRepo.UpdateAsync(empleado);
    }
   

    public async Task RegistrarEntradaAsync(string empleadoId)
    {
        var empleado = await _empleadoRepo.GetByIdAsync(empleadoId);
        if (empleado == null) throw new Exception("Empleado no encontrado.");

        var registros = await _fichajeRepo.GetAllAsync();
        var entradaAbierta = registros.Any(r => r.EmpleadoId == empleadoId && !r.HoraSalida.HasValue);

        if (entradaAbierta)
            throw new Exception("Ya existe una entrada registrada sin salida.");

        var fichaje = new RegistroFichaje
        {
            EmpleadoId = empleadoId,
            HoraEntrada = DateTime.UtcNow,
            HoraSalida = null
        };
        await _fichajeRepo.CreateAsync(fichaje);
    }

    public async Task RegistrarSalidaAsync(string empleadoId)
    {
        var empleado = await _empleadoRepo.GetByIdAsync(empleadoId);
        if (empleado == null) throw new Exception("Empleado no encontrado.");

        var registros = await _fichajeRepo.GetAllAsync();
        var ultimoFichaje = registros
            .Where(r => r.EmpleadoId == empleadoId && !r.HoraSalida.HasValue)
            .OrderByDescending(r => r.HoraEntrada)
            .FirstOrDefault();

        if (ultimoFichaje == null)
            throw new Exception("No hay un registro de entrada abierto para este empleado.");

        ultimoFichaje.HoraSalida = DateTime.UtcNow;
        await _fichajeRepo.UpdateAsync(ultimoFichaje);
    }
}