using System.Collections.Generic;

public class Empleado : BaseEntity
{
    public string NombreCompleto { get; set; }
    public string Departamento { get; set; }
    public string Posicion { get; set; }
    public bool Activo { get; set; } = true;

    public virtual ICollection<RegistroFichaje> RegistrosFichaje { get; set; }

    public Empleado()
    {
        RegistrosFichaje = new List<RegistroFichaje>();
    }
}