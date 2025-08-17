using EventiaSolution.Domain.Entities;
using EventiaSolution.Infrastructure.Repositories;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EventiaSolution.Infrastructure.Services
{
    public class NotificacionService
    {
        private readonly UnitOfWork _unitOfWork;

        public NotificacionService(UnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

        public async Task<IEnumerable<Notificacion>> GetAllAsync() => await _unitOfWork.Notificaciones.GetAllAsync();
        public async Task<Notificacion> GetByIdAsync(int id) => await _unitOfWork.Notificaciones.GetByIdAsync(id);

        public async Task AddAsync(Notificacion notificacion)
        {
            await _unitOfWork.Notificaciones.AddAsync(notificacion);
            await _unitOfWork.SaveAsync();
        }

        public async Task UpdateAsync(Notificacion notificacion)
        {
            await _unitOfWork.Notificaciones.UpdateAsync(notificacion);
            await _unitOfWork.SaveAsync();
        }

        public async Task DeleteAsync(int id)
        {
            await _unitOfWork.Notificaciones.DeleteAsync(id);
            await _unitOfWork.SaveAsync();
        }
    }
}


