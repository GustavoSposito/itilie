using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Museu_ITILIE.Context;
using Museu_ITILIE.Interfaces;
using Museu_ITILIE.Models;

namespace Museu_ITILIE.Repositories
{
    public class ObraRepository : IObraRepository
    {
        private readonly ItilieContext _context;

        public ObraRepository(ItilieContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Obra>> GetAllAsync()
        {
            return await _context.Obra.ToListAsync();
        }

        public async Task<Obra> GetByIdAsync(int id)
        {
            return await _context.Obra
                .FirstOrDefaultAsync(o => o.Id == id);
        }

        public async Task AddAsync(Obra obra)
        {
            await _context.Obra.AddAsync(obra);
        }

        // ====== NOVO MÉTODO ADICIONADO AQUI ======
        // Ele foi colocado aqui porque, além de adicionar, ele já roda o SaveChangesAsync 
        // para gravar de verdade a nova obra no seu banco de dados na mesma hora!
        public async Task AdicionarAsync(Obra obra)
        {
            await _context.Obra.AddAsync(obra);
            await _context.SaveChangesAsync();
        }
        // =========================================

        public void Update(Obra obra)
        {
            _context.Obra.Update(obra);
        }

        public void Delete(Obra obra)
        {
            _context.Obra.Remove(obra);
        }
        
        public async Task<bool> SaveChangesAsync()
        {
            return (await _context.SaveChangesAsync()) > 0;
        }

        public async Task<IEnumerable<Obra>> BuscarObrasAsync(string pesquisa)
        {
            if (string.IsNullOrWhiteSpace(pesquisa))
            {
                return await GetAllAsync();
            }

            return await _context.Obra
                .Where(o => o.Title.Contains(pesquisa) || o.Description.Contains(pesquisa))
                .ToListAsync();
        }
    }
}