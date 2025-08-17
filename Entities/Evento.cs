using EventiaSolution.Domain.Entities;

public class Evento
{
    public int Id { get; set; }
    public string Nombre { get; set; } = null!;
    public DateTime Fecha { get; set; }
    public string Lugar { get; set; } = null!;
    public string Ubicacion { get; set; }
    public string Descripcion { get; set; }

    public int OrganizadorId { get; set; }
    public Usuario Organizador { get; set; }
    public ICollection<Actividad> Actividades { get; set; }
    public ICollection<Invitado> Invitados { get; set; }
    public ICollection<Proveedor> Proveedores { get; set; }
    public ICollection<Tarea> Tareas { get; set; }
    public ICollection<Partida> Presupuestos { get; set; }
    public ICollection<Mesa> Mesas { get; set; }
}
