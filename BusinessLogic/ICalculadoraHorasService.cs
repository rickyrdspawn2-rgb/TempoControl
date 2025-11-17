using System.Threading.Tasks;

public interface ICalculadoraHorasService
{
    Task<ReporteMensual> CalcularHorasTrabajadasPorMes(int año, int mes);
}