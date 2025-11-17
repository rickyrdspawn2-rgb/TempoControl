
using System.Collections.Generic;

public class ReporteMensual
{
    public int Año { get; set; }
    public int Mes { get; set; }
    public List<DetalleReporte> DetallesPorEmpleado { get; set; }

    public ReporteMensual()
    {
        DetallesPorEmpleado = new List<DetalleReporte>();
    }
}