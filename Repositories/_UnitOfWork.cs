using EventiaSolution.Domain.Entities;
using EventiaSolution.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventiaSolution.Infrastructure.Repositories
{
    public class UnitOfWork
    {
        private readonly EventiaSolutionApplicationContext context;
        public ActividadRepository Actividades { get; }
        public ComentarioRepository Comentarios { get; }

        public EventoRepository Eventos { get; }

        public InvitadoRepository Invitados { get; }

        public MesaRepository Mesas { get; }

        public NotificacionRepository Notificaciones { get; }

        public PartidaRepository Partidas { get; }

        public ProveedorRepository Proveedores { get; }

        public TareaRepository Tareas { get; }
        public UsuarioRepository Usuarios { get; }

        public UnitOfWork(EventiaSolutionApplicationContext contex, EventoRepository eventoRepository, 
            ActividadRepository actividadRepository, ComentarioRepository comentarioRepository, 
            InvitadoRepository invitadoRepository, MesaRepository mesaRepository, 
            NotificacionRepository notificacionRepository, PartidaRepository partidaRepository,
            TareaRepository tareaRepository, ProveedorRepository proveedorRepository,
            UsuarioRepository usuarioRepository)

        {
            this.context = context;
            Eventos =  eventoRepository;
            Actividades = actividadRepository;
            Comentarios = comentarioRepository;
            Invitados = invitadoRepository;
            Mesas = mesaRepository;
            Notificaciones = notificacionRepository;
            Partidas = partidaRepository;
            Tareas = tareaRepository;
            Proveedores = proveedorRepository;
            Usuarios = usuarioRepository;
        }

        public async Task SaveAsync()
        {
            await context.SaveChangesAsync();
        }
        

    }
}
