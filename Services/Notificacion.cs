using EventiaSolution.Domain.Entities;
using EventiaSolution.Infrastructure.Repositories;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EventiaSolution.Infrastructure.Services
{
    public class ProveedorService
    {
        private readonly UnitOfWork _unitOfWork;

        public ProveedorService(UnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

        public async Task<IEnumerable<Proveedor>> GetAllAsync() => await _unitOfWork.Proveedores.GetAllAsync();
        public async Task<Proveedor> GetByIdAsync(int id) => await _unitOfWork.Proveedores.GetByIdAsync(id);

        public async Task AddAsync(Proveedor proveedor)
        {
            await _unitOfWork.Proveedores.AddAsync(proveedor);
            await _unitOfWork.SaveAsync();
        }

        public async Task UpdateAsync(Proveedor proveedor)
        {
            await _unitOfWork.Proveedores.UpdateAsync(proveedor);
            await _unitOfWork.SaveAsync();
        }

        public async Task DeleteAsync(int id)
        {
            await _unitOfWork.Proveedores.DeleteAsync(id);
            await _unitOfWork.SaveAsync();
        }
    }
}


