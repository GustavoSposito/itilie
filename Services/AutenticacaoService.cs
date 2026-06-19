using System;
using Museu_ITILIE.Interfaces;
using Museu_ITILIE.Models;

namespace Museu_ITILIE.Services
{
    public class AutenticacaoService
    {
        private readonly IUsuarioRepository _usuarioRepository;
        private readonly IArtistaRepository _artistaRepository;

        public AutenticacaoService(IUsuarioRepository usuarioRepository, IArtistaRepository artistaRepository)
        {
            _usuarioRepository = usuarioRepository;
            _artistaRepository = artistaRepository;
        }

        // Lógica para autenticar (verifica primeiro se é usuário, senão verifica se é artista)
        public object ValidarLogin(string email, string senha)
        {
            var usuario = _usuarioRepository.BuscarPorEmail(email);
            if (usuario != null && usuario.Senha == senha)
            {
                return usuario;
            }

            var artista = _artistaRepository.BuscarPorEmail(email);
            if (artista != null && artista.Senha == senha)
            {
                return autoPerfilArtista(artista);
            }

            return null;
        }

        public bool RegistrarUsuario(Usuario usuario)
        {
            if (_usuarioRepository.BuscarPorEmail(usuario.Email) != null || _artistaRepository.BuscarPorEmail(usuario.Email) != null)
                return false; // Email já cadastrado no sistema

            usuario.DataCadastro = DateTime.Now;
            _usuarioRepository.Cadastrar(usuario);
            return true;
        }

        public bool RegistrarArtista(Artista artista)
        {
            if (_usuarioRepository.BuscarPorEmail(artista.Email) != null || _artistaRepository.BuscarPorEmail(artista.Email) != null)
                return false; // Email já cadastrado no sistema

            artista.DataCadastro = DateTime.Now;
            _artistaRepository.Cadastrar(artista);
            return true;
        }

        private object autoPerfilArtista(Artista artista) => artista;
    }
}