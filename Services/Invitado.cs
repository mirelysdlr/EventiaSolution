using EventiaSolution.Domain.Entities;
using EventiaSolution.Infrastructure.Repositories;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EventiaSolution.Infrastructure.Services
{
    public class InvitadoService
    {
        private readonly UnitOfWork _unitOfWork;

        public InvitadoService(UnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

        public async Task<IEnumerable<Invitado>> GetAllAsync() => await _unitOfWork.Invitados.GetAllAsync();
        public async Task<Invitado> GetByIdAsync(int id) => await _unitOfWork.Invitados.GetByIdAsync(id);

        public async Task AddAsync(Invitado invitado)
        {
            await _unitOfWork.Invitados.AddAsync(invitado);
            await _unitOfWork.SaveAsync();
        }

        public async Task UpdateAsync(Invitado invitado)
        {
            await _unitOfWork.Invitados.UpdateAsync(invitado);
            await _unitOfWork.SaveAsync();
        }

        public async Task DeleteAsync(int id)
        {
            await _unitOfWork.Invitados.DeleteAsync(id);
            await _unitOfWork.SaveAsync();
        }
    }
}



