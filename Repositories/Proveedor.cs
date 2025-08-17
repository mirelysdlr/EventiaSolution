using EventiaSolution.Domain.Entities;
using EventiaSolution.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;


namespace EventiaSolution.Infrastructure.Repositories
{
    public class ProveedorRepository 
    {
        private readonly EventiaSolutionApplicationContext _context;

        public ProveedorRepository(EventiaSolutionApplicationContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Proveedor>> GetAllAsync()
        {
            return await _context.Proveedores.ToListAsync(); 
        }

        public async Task<Proveedor> GetByIdAsync(int id)
        {
            return await _context.Proveedores.FindAsync(id);
        }

        public async Task AddAsync(Proveedor actividad) 
        {
            await _context.Proveedores.AddAsync(actividad);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Proveedor actividad)
        {
            _context.Proveedores.Update(actividad);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var actividad = await GetByIdAsync(id);
            if (actividad != null)
            {
                _context.Proveedores.Remove(actividad);

            }
        }
    }
}


