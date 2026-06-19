using Museu_ITILIE.Models;

namespace Museu_ITILIE.Interfaces
{
    public interface IUsuarioRepository
    {
        void Cadastrar(Usuario usuario);
        Usuario BuscarPorEmail(string email);
    }
}