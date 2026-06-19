using System.Linq;
using Museu_ITILIE.Context;
using Museu_ITILIE.Interfaces;
using Museu_ITILIE.Models;

namespace Museu_ITILIE.Repositories
{
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly ItilieContext _context;

        public UsuarioRepository(ItilieContext context)
        {
            _context = context;
        }

        public void Cadastrar(Usuario usuario)
        {
            _context.Usuario.Add(usuario);
            _context.SaveChanges();
        }

        public Usuario BuscarPorEmail(string email)
        {
            return _context.Usuario.FirstOrDefault(u => u.Email == email);
        }
    }
}