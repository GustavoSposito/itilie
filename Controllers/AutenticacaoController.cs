using Microsoft.AspNetCore.Mvc;
using Museu_ITILIE.Models;
using Museu_ITILIE.Services;
using Microsoft.AspNetCore.Http; // Necessário para usar o Session

namespace Museu_ITILIE.Controllers
{
    public class AutenticacaoController : Controller
    {
        private readonly AutenticacaoService _autenticacaoService;

        public AutenticacaoController(AutenticacaoService autenticacaoService)
        {
            _autenticacaoService = autenticacaoService;
        }

        [HttpPost]
        public IActionResult Login(string email, string senha)
        {
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(senha))
            {
                return Json(new { sucesso = false, mensagem = "Preencha todos os campos." });
            }

            

           var contaAutenticada = (Usuario)_autenticacaoService.ValidarLogin(email, senha);

            if (contaAutenticada != null)
            {
            HttpContext.Session.SetString("UsuarioLogado", contaAutenticada.Nome);
                return Json(new { sucesso = true, mensagem = "Login realizado com sucesso!" });
                
            }
        return BadRequest();
        }

        [HttpPost]
        public IActionResult CadastrarUsuario(Usuario novoUsuario)
        {
            if (!ModelState.IsValid)
                return Json(new { sucesso = false, mensagem = "Dados inválidos." });

            bool sucesso = _autenticacaoService.RegistrarUsuario(novoUsuario);

            if (sucesso)
                return Json(new { sucesso = true, mensagem = "Usuário cadastrado com sucesso!" });

            return Json(new { sucesso = false, mensagem = "Este e-mail já está em uso." });
        }

        [HttpPost]
        public IActionResult CadastrarArtista(Artista novoArtista)
        {
            if (!ModelState.IsValid)
                return Json(new { sucesso = false, mensagem = "Dados inválidos." });

            bool sucesso = _autenticacaoService.RegistrarArtista(novoArtista);

            if (sucesso)
                return Json(new { sucesso = true, mensagem = "Artista cadastrado com sucesso!" });

            return Json(new { sucesso = false, mensagem = "Este e-mail já está em uso." });
        }

        [HttpGet]
        public IActionResult Sair()
        {
            // Limpa a sessão ao sair
            HttpContext.Session.Clear();
            
            // Redireciona para a tela inicial
            return RedirectToAction("Index", "Galeria");
        }
    }
}
