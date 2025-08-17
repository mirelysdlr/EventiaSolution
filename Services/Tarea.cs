using EventiaSolution.Domain.Entities;
using EventiaSolution.Infrastructure.Repositories;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EventiaSolution.Infrastructure.Services
{
    public class TareaService
    {
        private readonly UnitOfWork _unitOfWork;

        public TareaService(UnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

        public async Task<IEnumerable<Tarea>> GetAllAsync() => await _unitOfWork.Tareas.GetAllAsync();
        public async Task<Tarea> GetByIdAsync(int id) => await _unitOfWork.Tareas.GetByIdAsync(id);

        public async Task AddAsync(Tarea tarea)
        {
            await _unitOfWork.Tareas.AddAsync(tarea);
            await _unitOfWork.SaveAsync();
        }

        public async Task UpdateAsync(Tarea tarea)
        {
            await _unitOfWork.Tareas.UpdateAsync(tarea);
            await _unitOfWork.SaveAsync();
        }

        public async Task DeleteAsync(int id)
        {
            await _unitOfWork.Tareas.DeleteAsync(id);
            await _unitOfWork.SaveAsync();
        }
    }
}


