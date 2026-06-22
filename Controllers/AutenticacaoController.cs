using Microsoft.AspNetCore.Mvc;
using Museu_ITILIE.Models;
using Museu_ITILIE.Services;
using Microsoft.AspNetCore.Http;

namespace Museu_ITILIE.Controllers
{
    public class AutenticacaoController : Controller
    {
        private readonly AutenticacaoService _autenticacaoService;

        public AutenticacaoController(AutenticacaoService autenticacaoService)
        {
            _autenticacaoService = autenticacaoService;
        }

        // Abre a página de login (GET)
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        // Recebe os dados do formulário quando clica no botão (POST)
        [HttpPost]
        public IActionResult Login(string email, string senha)
        {
            // 1. Validação básica de campos vazios
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(senha))
            {
                ViewBag.Erro = "Preencha todos os campos.";
                return View();
            }

            // 2. Executa a validação no Service (retorna a conta encontrada ou null)
            var contaAutenticada = _autenticacaoService.ValidarLogin(email, senha);

            // 3. Se a conta existir, descobre o tipo dela e faz o login
           if (contaAutenticada != null)
            {
                string nomeUsuario = "";
                string tipoUsuario = "";
                int idLogado = 0;

                if (contaAutenticada is Usuario usuario)
                {
                    nomeUsuario = usuario.Nome;
                    idLogado = usuario.IdUsuario;
                    tipoUsuario = "Usuario";
                }
                else if (contaAutenticada is Artista artista)
                {
                    nomeUsuario = artista.Nome;
                    idLogado = artista.IdArtista;
                    tipoUsuario = "Artista";
    }

    // Salva as credenciais completas na sessão
    HttpContext.Session.SetString("UsuarioLogado", nomeUsuario);
    HttpContext.Session.SetString("TipoUsuario", tipoUsuario);
    HttpContext.Session.SetInt32("IdLogado", idLogado);
    
    return RedirectToAction("Index", "Galeria");
}

            // 4. Se chegou aqui, é porque o ValidarLogin retornou null (dados incorretos)
            ViewBag.Erro = "E-mail ou senha incorretos.";
            return View();
        }

        // Rota para cadastro de novos usuários comuns
        [HttpPost]
        public IActionResult CadastrarUsuario(Usuario novoUsuario)
        {
            if (!ModelState.IsValid)
                return Json(new { sucesso = false, message = "Dados inválidos." });

            bool sucesso = _autenticacaoService.RegistrarUsuario(novoUsuario);

            if (sucesso)
                return Json(new { sucesso = true, message = "Usuário cadastrado com sucesso!" });

            return Json(new { sucesso = false, message = "Este e-mail já está em uso." });
        }

        // Rota para cadastro de novos artistas
        [HttpPost]
        public IActionResult CadastrarArtista(Artista novoArtista)
        {
            if (!ModelState.IsValid)
                return Json(new { sucesso = false, message = "Dados inválidos." });

            bool sucesso = _autenticacaoService.RegistrarArtista(novoArtista);

            if (sucesso)
                return Json(new { sucesso = true, message = "Artista cadastrado com sucesso!" });

            return Json(new { sucesso = false, message = "Este e-mail já está em uso." });
        }

        // Rota de Logout (Limpa a sessão e desloga)
        [HttpGet]
        public IActionResult Sair()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Galeria");
        }
    }
}