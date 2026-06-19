using System.Collections.Generic;
using System.Threading.Tasks;
using Museu_ITILIE.Models;

namespace Museu_ITILIE.Interfaces
{
    public interface IObraRepository
    {
        Task<IEnumerable<Obra>> GetAllAsync();
        Task<Obra> GetByIdAsync(int id);
        Task AddAsync(Obra obra);
        void Update(Obra obra);
        void Delete(Obra obra);
        Task<bool> SaveChangesAsync();
        Task<IEnumerable<Obra>> BuscarObrasAsync(string pesquisa);
    }
}