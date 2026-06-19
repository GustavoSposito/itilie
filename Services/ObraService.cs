using System.Collections.Generic;
using Museu_ITILIE.Interfaces;
using Museu_ITILIE.Models;

namespace Museu_ITILIE.Services
{
    public class ObraService
    {
        private readonly IObraRepository _obraRepository;

        public ObraService(IObraRepository obraRepository)
        {
            _obraRepository = obraRepository;
        }

        public IEnumerable<Obra> ObterGaleriaCompleta(string pesquisa)
        {
            var obras = _obraRepository.BuscarObrasAsync(pesquisa).GetAwaiter().GetResult();
            
            foreach (var obra in obras)
            {
                if (obra.Artist != null)
                {
                    obra.Author = obra.Artist;
                }
            }

            return obras;
        }

        public Obra ObterObraPorId(int id)
        {
            var obra = _obraRepository.GetByIdAsync(id).GetAwaiter().GetResult();
            
            if (obra != null && obra.Artist != null)
            {
                obra.Author = obra.Artist;
            }

            return obra;
        }

        public void AdicionarObra(Obra novaObra)
        {
            if (!string.IsNullOrEmpty(novaObra.Author))
            {
                novaObra.Artist = novaObra.Author;
            }

            _obraRepository.AddAsync(novaObra).GetAwaiter().GetResult();
            _obraRepository.SaveChangesAsync().GetAwaiter().GetResult();
        }

        // 🗑️ MÉTODO DE EXCLUSÃO TOTALMENTE CORRIGIDO
        public void DeletarObra(int id)
        {
            // 1. Busca a obra para saber se ela realmente existe
            var obra = _obraRepository.GetByIdAsync(id).GetAwaiter().GetResult();
            
            if (obra != null)
            {
                // 2. Usa o método correto da sua interface (síncrono e passando o objeto)
                _obraRepository.Delete(obra);
                
                // 3. Salva a exclusão definitiva no banco de dados
                _obraRepository.SaveChangesAsync().GetAwaiter().GetResult();
            }
        }
    }
}