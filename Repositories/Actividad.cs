using EventiaSolution.Domain.Entities;
using EventiaSolution.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;


namespace EventiaSolution.Infrastructure.Repositories
{
    public class ActividadRepository 
    {
        private readonly EventiaSolutionApplicationContext _context;

        public ActividadRepository(EventiaSolutionApplicationContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Actividad>> GetAllAsync()
        {
            return await _context.Actividades.ToListAsync(); 
        }

        public async Task<Actividad> GetByIdAsync(int id)
        {
            return await _context.Actividades.FindAsync(id);
        }

        public async Task AddAsync(Actividad actividad) 
        {
            await _context.Actividades.AddAsync(actividad);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Actividad actividad)
        {
            _context.Actividades.Update(actividad);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var actividad = await GetByIdAsync(id);
            if (actividad != null)
            {
                _context.Actividades.Remove(actividad);

            }
        }
    }
}


