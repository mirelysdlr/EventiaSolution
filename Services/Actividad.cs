using EventiaSolution.Domain.Entities;
using EventiaSolution.Infrastructure.Repositories;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EventiaSolution.Infrastructure.Services
{
    public class ActividadService
    {
        private readonly UnitOfWork _unitOfWork;

        public ActividadService(UnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<Actividad>> GetAllAsync()
        {
            return await _unitOfWork.Actividades.GetAllAsync();
        }

        public async Task<Actividad> GetByIdAsync(int id)
        {
            return await _unitOfWork.Actividades.GetByIdAsync(id);
        }

        public async Task AddAsync(Actividad actividad)
        {
            await _unitOfWork.Actividades.AddAsync(actividad);
            await _unitOfWork.SaveAsync();
        }

        public async Task UpdateAsync(Actividad actividad)
        {
            await _unitOfWork.Actividades.UpdateAsync(actividad);
            await _unitOfWork.SaveAsync();
        }

        public async Task DeleteAsync(int id)
        {
            await _unitOfWork.Actividades.DeleteAsync(id);
            await _unitOfWork.SaveAsync();
        }
    }
}


