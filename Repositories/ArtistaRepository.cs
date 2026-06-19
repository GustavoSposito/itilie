using System;
using System.Collections.Generic;
using Museu_ITILIE.Interfaces; // <-- Este using deve funcionar agora
using Museu_ITILIE.Models;
using Museu_ITILIE.Context;

namespace Museu_ITILIE.Repositories
{
    // A classe deve implementar os métodos definidos na interface
    public class ArtistaRepository : IArtistaRepository
    {
        private readonly ItilieContext _context;

        public ArtistaRepository(ItilieContext context)
        {
            _context = context;
        }

        public void Cadastrar(Artista artista)
        {
            _context.Artista.Add(artista);
            _context.SaveChanges();
        }

        public Artista BuscarPorEmail(string email)
        {
            // Exemplo de implementação
            return _context.Artista.FirstOrDefault(a => a.Email == email);
        }
    }
}