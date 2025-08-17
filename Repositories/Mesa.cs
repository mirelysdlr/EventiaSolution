using EventiaSolution.Domain.Entities;
using EventiaSolution.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;


namespace EventiaSolution.Infrastructure.Repositories
{
    public class MesaRepository 
    {
        private readonly EventiaSolutionApplicationContext _context;

        public MesaRepository(EventiaSolutionApplicationContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Mesa>> GetAllAsync()
        {
            return await _context.Mesas.ToListAsync(); 
        }

        public async Task<Mesa> GetByIdAsync(int id)
        {
            return await _context.Mesas.FindAsync(id);
        }

        public async Task AddAsync(Mesa actividad) 
        {
            await _context.Mesas.AddAsync(actividad);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Mesa actividad)
        {
            _context.Mesas.Update(actividad);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var actividad = await GetByIdAsync(id);
            if (actividad != null)
            {
                _context.Mesas.Remove(actividad);

            }
        }
    }
}


