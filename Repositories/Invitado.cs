using EventiaSolution.Domain.Entities;
using EventiaSolution.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;


namespace EventiaSolution.Infrastructure.Repositories
{
    public class InvitadoRepository 
    {
        private readonly EventiaSolutionApplicationContext _context;

        public InvitadoRepository(EventiaSolutionApplicationContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Invitado>> GetAllAsync()
        {
            return await _context.Invitados.ToListAsync(); 
        }

        public async Task<Invitado> GetByIdAsync(int id)
        {
            return await _context.Invitados.FindAsync(id);
        }

        public async Task AddAsync(Invitado actividad) 
        {
            await _context.Invitados.AddAsync(actividad);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Invitado actividad)
        {
            _context.Invitados.Update(actividad);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var actividad = await GetByIdAsync(id);
            if (actividad != null)
            {
                _context.Invitados.Remove(actividad);

            }
        }
    }
}


