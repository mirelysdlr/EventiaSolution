using EventiaSolution.Domain.Entities;
using EventiaSolution.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;


namespace EventiaSolution.Infrastructure.Repositories
{
    public class ComentarioRepository 
    {
        private readonly EventiaSolutionApplicationContext _context;

        public ComentarioRepository(EventiaSolutionApplicationContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Comentario>> GetAllAsync()
        {
            return await _context.Comentarios.ToListAsync(); 
        }

        public async Task<Comentario> GetByIdAsync(int id)
        {
            return await _context.Comentarios.FindAsync(id);
        }

        public async Task AddAsync(Comentario actividad) 
        {
            await _context.Comentarios.AddAsync(actividad);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Comentario actividad)
        {
            _context.Comentarios.Update(actividad);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var actividad = await GetByIdAsync(id);
            if (actividad != null)
            {
                _context.Comentarios.Remove(actividad);

            }
        }
    }
}


