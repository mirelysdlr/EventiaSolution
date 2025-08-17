using EventiaSolution.Domain.Entities;

public class EventoDTo
{
    public int Id { get; set; }
    public string Nombre { get; set; } = null!;
    public DateTime Fecha { get; set; }
    public string Lugar { get; set; } = null!;
    public string Ubicacion { get; set; }
    public string Descripcion { get; set; }

    public int OrganizadorId { get; set; }
    public UsuarioDTo Organizador { get; set; }
    public ICollection<ActividadDTo> Actividades { get; set; }
    public ICollection<InvitadoDTo> Invitados { get; set; }
    public ICollection<ProveedorDTo> Proveedores { get; set; }
    public ICollection<TareaDTo> Tareas { get; set; }
    public ICollection<PartidaDTo> Presupuestos { get; set; }
    public ICollection<MesaDTo> Mesas { get; set; }
}
