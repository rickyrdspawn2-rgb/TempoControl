
using System.Collections.Generic;
using System.Threading.Tasks;

public interface IEmpleadoService
{
    Task CrearEmpleadoAsync(string nombre, string depto, string pos);
    Task DesactivarEmpleadoAsync(string id);
    Task<Empleado> GetEmpleadoAsync(string id);
    Task<IEnumerable<Empleado>> GetAllEmpleadosAsync();
    Task RegistrarEntradaAsync(string empleadoId);
    Task RegistrarSalidaAsync(string empleadoId);

    Task UpdateEmpleadoAsync(Empleado empleado);
}