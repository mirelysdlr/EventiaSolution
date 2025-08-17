using EventiaSolution.Domain.Entities;
using EventiaSolution.Infrastructure.Repositories;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EventiaSolution.Infrastructure.Services
{
    public class PartidaService
    {
        private readonly UnitOfWork _unitOfWork;

        public PartidaService(UnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

        public async Task<IEnumerable<Partida>> GetAllAsync() => await _unitOfWork.Partidas.GetAllAsync();
        public async Task<Partida> GetByIdAsync(int id) => await _unitOfWork.Partidas.GetByIdAsync(id);

        public async Task AddAsync(Partida partida)
        {
            await _unitOfWork.Partidas.AddAsync(partida);
            await _unitOfWork.SaveAsync();
        }

        public async Task UpdateAsync(Partida partida)
        {
            await _unitOfWork.Partidas.UpdateAsync(partida);
            await _unitOfWork.SaveAsync();
        }

        public async Task DeleteAsync(int id)
        {
            await _unitOfWork.Partidas.DeleteAsync(id);
            await _unitOfWork.SaveAsync();
        }
    }
}

