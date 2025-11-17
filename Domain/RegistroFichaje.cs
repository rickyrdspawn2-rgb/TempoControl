using System;

public class RegistroFichaje : BaseEntity
{
    public DateTime HoraEntrada { get; set; }
    public DateTime? HoraSalida { get; set; }
    public string EmpleadoId { get; set; }
    public virtual Empleado Empleado { get; set; }

    public TimeSpan? DuracionJornada
    {
        get
        {
            if (!HoraSalida.HasValue)
                return null;

            return HoraSalida.Value - HoraEntrada;
        }
    }
}