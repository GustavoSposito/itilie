using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Museu_ITILIE.Services;
using Museu_ITILIE.Models;
using Museu_ITILIE.Context;
using Microsoft.EntityFrameworkCore;
using System;
using System.IO;
using System.Linq;

namespace Museu_ITILIE.Controllers
{
    public class GaleriaController : Controller
    {
        private readonly ObraService _obraService;
        private readonly ItilieContext _context;

        public GaleriaController(ObraService obraService, ItilieContext context)
        {
            _obraService = obraService;
            _context = context;
        }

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

            ViewBag.Categories = todasAsObras.Select(o => o.Category).Where(c => c != null).Distinct().ToList();
            ViewBag.Courses = todasAsObras.Select(o => o.AcademicCourse).Where(c => c != null).Distinct().ToList();
            ViewBag.Units = todasAsObras.Select(o => o.SedeRegional).Where(u => u != null).Distinct().ToList();

            ViewBag.SelectedCategory = category;
            ViewBag.SelectedCourse = course;
            ViewBag.SelectedUnit = unit;
            ViewBag.SearchQuery = searchQuery;

            return View(obrasQuery.ToList());
        }

        public IActionResult Details(int id)
        {
            var obra = _obraService.ObterObraPorId(id);
            if (obra == null) return NotFound();

            var comentarios = _context.Comentario_Obra
                .Where(c => c.IdObra == id)
                .OrderByDescending(c => c.DataComentario)
                .ToList();

            foreach (var c in comentarios)
            {
                if (c.IdUsuario.HasValue)
                {
                    var user = _context.Usuario.FirstOrDefault(u => u.IdUsuario == c.IdUsuario);
                    c.Author = user?.Nome ?? "Membro da Comunidade";
                }
                else if (c.IdArtista.HasValue)
                {
                    var artist = _context.Artista.FirstOrDefault(a => a.IdArtista == c.IdArtista);
                    c.Author = artist?.Nome ?? "Membro da Comunidade";
                }
                else
                {
                    c.Author = "Membro da Comunidade";
                }
            }

            obra.Comments = comentarios;
            obra.Likes = _context.Like_Obra.Count(l => l.IdObra == id);

            return View(obra);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequestSizeLimit(104857600)]
        public IActionResult Publish(Obra novaObra, IFormFile arquivoUpload)
        {
            ModelState.Remove("Image");

            if (ModelState.IsValid)
            {
                if (arquivoUpload != null && arquivoUpload.Length > 0)
                {
                    var pastaDestino = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");
                    if (!Directory.Exists(pastaDestino)) Directory.CreateDirectory(pastaDestino);
                    
                    var extensao = Path.GetExtension(arquivoUpload.FileName).ToLower();
                    var nomeUnicoArquivo = Guid.NewGuid().ToString() + extensao;
                    var caminhoCompleto = Path.Combine(pastaDestino, nomeUnicoArquivo);
                    
                    using (var stream = new FileStream(caminhoCompleto, FileMode.Create))
                    {
                        arquivoUpload.CopyTo(stream);
                    }
                    novaObra.Image = "/uploads/" + nomeUnicoArquivo;
                }
                _obraService.AdicionarObra(novaObra);
                return RedirectToAction("Index");
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            _obraService.DeletarObra(id);
            return RedirectToAction("Index", "Galeria");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
       public IActionResult ToggleLike(int id)
{
    var tipoUsuario = HttpContext.Session.GetString("TipoUsuario");
    var idLogado = HttpContext.Session.GetInt32("IdLogado");

    if (string.IsNullOrEmpty(tipoUsuario) || idLogado == null)
        return RedirectToAction("Login", "Autenticacao");

    LikeObra? likeExistente = (tipoUsuario == "Usuario")
        ? _context.Like_Obra.FirstOrDefault(l => l.IdObra == id && l.IdUsuario == idLogado)
        : _context.Like_Obra.FirstOrDefault(l => l.IdObra == id && l.IdArtista == idLogado);

    if (likeExistente == null)
    {
        var novoLike = new LikeObra
        {
            IdObra = id,
            DataLike = DateTime.Now,
            IdUsuario = (tipoUsuario == "Usuario") ? idLogado : null,
            IdArtista = (tipoUsuario == "Artista") ? idLogado : null
        };

        // ← linha chave que resolve o erro
        _context.Entry(novoLike).State = EntityState.Added;
        _context.SaveChanges();
    }
    else
    {
        _context.Like_Obra.Remove(likeExistente);
        _context.SaveChanges();
    }

    return RedirectToAction("Details", new { id = id });
}

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AddComment(int idObra, string textoComentario)
        {
            var tipoUsuario = HttpContext.Session.GetString("TipoUsuario");
            var idLogado = HttpContext.Session.GetInt32("IdLogado");

            if (string.IsNullOrEmpty(tipoUsuario) || idLogado == null)
            {
                return RedirectToAction("Login", "Autenticacao");
            }

            if (string.IsNullOrEmpty(textoComentario))
            {
                return RedirectToAction("Details", new { id = idObra });
            }

            var novoComentario = new ComentarioObra
            {
                IdObra = idObra,
                Texto = textoComentario,
                DataComentario = DateTime.Now,
                IdUsuario = (tipoUsuario == "Usuario") ? idLogado : null,
                IdArtista = (tipoUsuario == "Artista") ? idLogado : null
            };

            _context.Comentario_Obra.Add(novoComentario);
            _context.SaveChanges();

            return RedirectToAction("Details", new { id = idObra });
        }
    }
}