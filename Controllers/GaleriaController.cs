using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http; // Necessário para usar o IFormFile
using Museu_ITILIE.Services;
using Museu_ITILIE.Models;
using System;
using System.IO;
using System.Linq;

namespace Museu_ITILIE.Controllers
{
    public class GaleriaController : Controller
    {
        private readonly ObraService _obraService;

        // O construtor recebe o Service que você criou
        public GaleriaController(ObraService obraService)
        {
            _obraService = obraService;
        }

        // 1. ROTA DA TELA DA GALERIA (GET) - Gerencia a listagem e os filtros de busca
        public IActionResult Index(string? category, string? course, string? unit, string? searchQuery)
        {
            var todasAsObras = _obraService.ObterGaleriaCompleta(searchQuery ?? "");
            var obrasQuery = todasAsObras.AsQueryable();

            if (!string.IsNullOrEmpty(category))
                obrasQuery = obrasQuery.Where(o => o.Category == category);

            if (!string.IsNullOrEmpty(course))
                obrasQuery = obrasQuery.Where(o => o.AcademicCourse == course);

            if (!string.IsNullOrEmpty(unit))
                obrasQuery = obrasQuery.Where(o => o.SedeRegional == unit);

            // Monta as listas dinâmicas dos filtros baseadas nas obras existentes
            ViewBag.Categories = todasAsObras.Select(o => o.Category).Where(c => c != null).Distinct().ToList();
            ViewBag.Courses = todasAsObras.Select(o => o.AcademicCourse).Where(c => c != null).Distinct().ToList();
            ViewBag.Units = todasAsObras.Select(o => o.SedeRegional).Where(u => u != null).Distinct().ToList();

            // Mantém os estados selecionados na tela para o usuário saber o que filtrou
            ViewBag.SelectedCategory = category;
            ViewBag.SelectedCourse = course;
            ViewBag.SelectedUnit = unit;
            ViewBag.SearchQuery = searchQuery;

            return View(obrasQuery.ToList());
        }

        // 2. NOVA ROTA DE DETALHES (GET) - Corrige o erro 404 ao tentar abrir uma obra específica
        public IActionResult Details(int id)
        {
            // Busca os dados da obra no Service pelo ID dela
            var obra = _obraService.ObterObraPorId(id);
            
            // Se a obra não for encontrada por segurança, manda um aviso de erro
            if (obra == null)
            {
                return NotFound();
            }
            
            // Se der tudo certo, abre a tela Details.cshtml passando as informações da obra
            return View(obra);
        }

        // 3. ROTA DE PUBLICAÇÃO (POST) - Recebe o formulário e processa arquivos físicos
        [HttpPost]
        [ValidateAntiForgeryToken] // Proteção de segurança
        [RequestSizeLimit(104857600)] // 🔥 Mantido aqui: Libera uploads de até 100MB
        public IActionResult Publish(Obra novaObra, IFormFile arquivoUpload)
        {
            // Remove o campo 'Image' da validação automática do .NET.
            // Como mudamos o campo para upload de arquivo, a string 'Image' será preenchida manualmente via código abaixo.
            ModelState.Remove("Image");

            if (ModelState.IsValid)
            {
                // Verifica se o usuário realmente enviou, arrastou ou escolheu um arquivo válido
                if (arquivoUpload != null && arquivoUpload.Length > 0)
                {
                    // Pasta "uploads" dentro do wwwroot
                    var pastaDestino = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");
                    
                    // Se a pasta não existir no projeto, cria automaticamente
                    if (!Directory.Exists(pastaDestino))
                    {
                        Directory.CreateDirectory(pastaDestino);
                    }
                    
                    // Pega a extensão original do arquivo
                    var extensao = Path.GetExtension(arquivoUpload.FileName).ToLower();
                    
                    // Gera um nome único aleatório (GUID)
                    var nomeUnicoArquivo = Guid.NewGuid().ToString() + extensao;
                    
                    // Une o caminho da pasta com o nome único gerado
                    var caminhoCompleto = Path.Combine(pastaDestino, nomeUnicoArquivo);
                    
                    // Grava fisicamente o arquivo temporário enviado na pasta definitiva do servidor
                    using (var stream = new FileStream(caminhoCompleto, FileMode.Create))
                    {
                        arquivoUpload.CopyTo(stream);
                    }
                    
                    // Alimenta a propriedade da Obra com o caminho interno
                    novaObra.Image = "/uploads/" + nomeUnicoArquivo;
                }

                // Envia o objeto da Obra totalmente preenchido para o Service persistir
                _obraService.AdicionarObra(novaObra);

                // Redireciona com sucesso e atualiza a tela da Galeria
                return RedirectToAction("Index");
            }

            // Se cair aqui por alguma falha de validação dos dados, apenas recarrega a página de forma segura
            return RedirectToAction("Index");
        }

        // 🗑️ ROTA DE EXCLUSÃO (POST) - CORRIGIDA PARA USAR O SERVICE
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
        // Chama o método síncrono que acabamos de ajustar no ObraService
            _obraService.DeletarObra(id);

        // Redireciona de volta para a galeria limpa
            return RedirectToAction("Index", "Galeria");
        }
    }
}