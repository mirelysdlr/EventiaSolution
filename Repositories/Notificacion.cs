using EventiaSolution.Domain.Entities;
using EventiaSolution.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;


namespace EventiaSolution.Infrastructure.Repositories
{
    public class NotificacionRepository 
    {
        private readonly EventiaSolutionApplicationContext _context;

        public NotificacionRepository(EventiaSolutionApplicationContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Notificacion>> GetAllAsync()
        {
            return await _context.Notificaciones.ToListAsync(); 
        }

        public async Task<Notificacion> GetByIdAsync(int id)
        {
            return await _context.Notificaciones.FindAsync(id);
        }

        public async Task AddAsync(Notificacion actividad) 
        {
            await _context.Notificaciones.AddAsync(actividad);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Notificacion actividad)
        {
            _context.Notificaciones.Update(actividad);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var actividad = await GetByIdAsync(id);
            if (actividad != null)
            {
                _context.Notificaciones.Remove(actividad);

            }
        }
    }
}


