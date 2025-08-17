using EventiaSolution.Domain.Entities;
using EventiaSolution.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;


namespace EventiaSolution.Infrastructure.Repositories
{
    public class EventoRepository 
    {
        private readonly EventiaSolutionApplicationContext _context;

        public EventoRepository(EventiaSolutionApplicationContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Evento>> GetAllAsync()
        {
            return await _context.Eventos.ToListAsync(); 
        }

        public async Task<Evento> GetByIdAsync(int id)
        {
            return await _context.Eventos.FindAsync(id);
        }

        public async Task AddAsync(Evento actividad) 
        {
            await _context.Eventos.AddAsync(actividad);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Evento actividad)
        {
            _context.Eventos.Update(actividad);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var actividad = await GetByIdAsync(id);
            if (actividad != null)
            {
                _context.Eventos.Remove(actividad);

            }
        }
    }
}


