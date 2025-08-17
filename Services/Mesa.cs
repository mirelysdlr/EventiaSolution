using EventiaSolution.Domain.Entities;
using EventiaSolution.Infrastructure.Repositories;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EventiaSolution.Infrastructure.Services
{
    public class MesaService
    {
        private readonly UnitOfWork _unitOfWork;

        public MesaService(UnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

        public async Task<IEnumerable<Mesa>> GetAllAsync() => await _unitOfWork.Mesas.GetAllAsync();
        public async Task<Mesa> GetByIdAsync(int id) => await _unitOfWork.Mesas.GetByIdAsync(id);

        public async Task AddAsync(Mesa mesa)
        {
            await _unitOfWork.Mesas.AddAsync(mesa);
            await _unitOfWork.SaveAsync();
        }

        public async Task UpdateAsync(Mesa mesa)
        {
            await _unitOfWork.Mesas.UpdateAsync(mesa);
            await _unitOfWork.SaveAsync();
        }

        public async Task DeleteAsync(int id)
        {
            await _unitOfWork.Mesas.DeleteAsync(id);
            await _unitOfWork.SaveAsync();
        }
    }
}



