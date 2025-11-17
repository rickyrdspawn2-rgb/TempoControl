
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System; 

public class CalculadoraHorasService : ICalculadoraHorasService
{
    private readonly IRepository<RegistroFichaje> _registroRepository;
    private readonly IRepository<Empleado> _empleadoRepository;

    public CalculadoraHorasService(
        IRepository<RegistroFichaje> registroRepository,
        IRepository<Empleado> empleadoRepository)
    {
        _registroRepository = registroRepository;
        _empleadoRepository = empleadoRepository;
    }

    public async Task<ReporteMensual> CalcularHorasTrabajadasPorMes(int año, int mes)
    {
        var empleados = await _empleadoRepository.GetAllAsync();

        var reporte = new ReporteMensual { Mes = mes, Año = año };

        foreach (var empleado in empleados)
        {
            var registrosMes = await ObtenerRegistrosPorMes(empleado.Id, año, mes);

            reporte.DetallesPorEmpleado.Add(new DetalleReporte
            {
                EmpleadoId = empleado.Id,
                NombreCompleto = empleado.NombreCompleto,
                TotalHorasTrabajadas = CalcularTotalHoras(registrosMes),
                DiasTrabajados = ObtenerDiasTrabajados(registrosMes)
            });
        }
        return reporte;
    }

    private async Task<IEnumerable<RegistroFichaje>> ObtenerRegistrosPorMes(
        string empleadoId, int año, int mes)
    {
        var todosLosRegistros = await _registroRepository.GetAllAsync();

  
        return todosLosRegistros
            .Where(r => r.EmpleadoId == empleadoId
                         && r.HoraEntrada.Year == año
                         && r.HoraEntrada.Month == mes)
            .ToList();
    }

    private TimeSpan CalcularTotalHoras(IEnumerable<RegistroFichaje> registros)
    {
        var total = TimeSpan.Zero;
        foreach (var registro in registros)
        {
            if (registro.DuracionJornada.HasValue)
            {
                total += registro.DuracionJornada.Value;
            }
        }
        return total;
    }

    private int ObtenerDiasTrabajados(IEnumerable<RegistroFichaje> registros)
    {
        return registros
            .Where(r => r.HoraSalida.HasValue) 
            .Select(r => r.HoraEntrada.Date)
            .Distinct()
            .Count();
    }
}