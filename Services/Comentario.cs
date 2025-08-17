using EventiaSolution.Domain.Entities;
using EventiaSolution.Infrastructure.Repositories;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EventiaSolution.Infrastructure.Services
{
    public class ComentarioService
    {
        private readonly UnitOfWork _unitOfWork;

        public ComentarioService(UnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

        public async Task<IEnumerable<Comentario>> GetAllAsync() => await _unitOfWork.Comentarios.GetAllAsync();
        public async Task<Comentario> GetByIdAsync(int id) => await _unitOfWork.Comentarios.GetByIdAsync(id);

        public async Task AddAsync(Comentario comentario)
        {
            await _unitOfWork.Comentarios.AddAsync(comentario);
            await _unitOfWork.SaveAsync();
        }

        public async Task UpdateAsync(Comentario comentario)
        {
            await _unitOfWork.Comentarios.UpdateAsync(comentario);
            await _unitOfWork.SaveAsync();
        }

        public async Task DeleteAsync(int id)
        {
            await _unitOfWork.Comentarios.DeleteAsync(id);
            await _unitOfWork.SaveAsync();
        }
    }
}



