using System;

public abstract class BaseEntity
{
    public string Id { get; set; }
    public DateTime FechaCreacion { get; set; }
    public DateTime? FechaModificacion { get; set; }

    public BaseEntity()
    {
        Id = Guid.NewGuid().ToString();
        FechaCreacion = DateTime.UtcNow;
    }
}