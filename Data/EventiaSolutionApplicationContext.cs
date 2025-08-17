using EventiaSolution.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;


namespace EventiaSolution.Infrastructure.Data
{
    public class EventiaSolutionApplicationContext : DbContext
    {
        public EventiaSolutionApplicationContext(DbContextOptions<EventiaSolutionApplicationContext> options)
            : base(options) { }

        public DbSet<Evento> Eventos { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Actividad> Actividades { get; set; }
        public DbSet<Comentario> Comentarios { get; set; }
        public DbSet<Invitado> Invitados { get; set; }
        public DbSet<Partida> Partidas { get; set; }
        public DbSet<Tarea> Tareas { get; set; }
        public DbSet<Proveedor> Proveedores { get; set; }
        public DbSet<Mesa> Mesas { get; set; }
        public DbSet<InvitadoMesa> InvitadoMesas { get; set; }
        public DbSet<Notificacion> Notificaciones { get; set; }




        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Evento>()
                .HasOne(e => e.Organizador)
                .WithMany(u => u.EventosOrganizados)
                .HasForeignKey(e => e.OrganizadorId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<InvitadoMesa>()
                .HasOne(im => im.Mesa)
                .WithMany(m => m.InvitadosAsignados)
                .HasForeignKey(im => im.MesaId);

            modelBuilder.Entity<InvitadoMesa>()
                .HasOne(im => im.Invitado)
                .WithMany()
                .HasForeignKey(im => im.InvitadoId);

            modelBuilder.Entity<Invitado>()
                .HasOne(i => i.Evento)
                .WithMany(e => e.Invitados)
                .HasForeignKey(i => i.EventoId);

          
            modelBuilder.Entity<Proveedor>()
                .HasOne(p => p.Evento)
                .WithMany(e => e.Proveedores)
                .HasForeignKey(p => p.EventoId);

            modelBuilder.Entity<Mesa>()
                .HasOne(m => m.Evento)
                .WithMany(e => e.Mesas)
                .HasForeignKey(m => m.EventoId);

            modelBuilder.Entity<Notificacion>()
                .HasOne(n => n.Evento)
                .WithMany()
                .HasForeignKey(n => n.EventoId);

            modelBuilder.Entity<Notificacion>()
                .HasOne(n => n.Usuario)
                .WithMany()
                .HasForeignKey(n => n.UsuarioId);
        }
    }
}

