using EventiaSolution.Domain.Entities;
using EventiaSolution.Infrastructure.Repositories;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EventiaSolution.Infrastructure.Services
{
    public class EventoService
    {
        private readonly UnitOfWork _unitOfWork;

        public EventoService(UnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

        public async Task<IEnumerable<Evento>> GetAllAsync() => await _unitOfWork.Eventos.GetAllAsync();
        public async Task<Evento> GetByIdAsync(int id) => await _unitOfWork.Eventos.GetByIdAsync(id);

        public async Task AddAsync(Evento evento)
        {
            await _unitOfWork.Eventos.AddAsync(evento);
            await _unitOfWork.SaveAsync();
        }

        public async Task UpdateAsync(Evento evento)
        {
            await _unitOfWork.Eventos.UpdateAsync(evento);
            await _unitOfWork.SaveAsync();
        }

        public async Task DeleteAsync(int id)
        {
            await _unitOfWork.Eventos.DeleteAsync(id);
            await _unitOfWork.SaveAsync();
        }
    }
}



