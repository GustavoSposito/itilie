using Museu_ITILIE.Models;

namespace Museu_ITILIE.Interfaces
{
    public interface IArtistaRepository
    {
        void Cadastrar(Artista artista);
        Artista BuscarPorEmail(string email);
    }
}