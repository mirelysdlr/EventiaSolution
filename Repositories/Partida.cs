using EventiaSolution.Domain.Entities;
using EventiaSolution.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;


namespace EventiaSolution.Infrastructure.Repositories
{
    public class PartidaRepository 
    {
        private readonly EventiaSolutionApplicationContext _context;

        public PartidaRepository(EventiaSolutionApplicationContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Partida>> GetAllAsync()
        {
            return await _context.Partidas.ToListAsync(); 
        }

        public async Task<Partida> GetByIdAsync(int id)
        {
            return await _context.Partidas.FindAsync(id);
        }

        public async Task AddAsync(Partida actividad) 
        {
            await _context.Partidas.AddAsync(actividad);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Partida actividad)
        {
            _context.Partidas.Update(actividad);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var actividad = await GetByIdAsync(id);
            if (actividad != null)
            {
                _context.Partidas.Remove(actividad);

            }
        }
    }
}


