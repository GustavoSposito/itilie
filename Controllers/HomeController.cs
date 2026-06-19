using Microsoft.AspNetCore.Mvc;

namespace Museu_ITILIE.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            // Se alguém por acaso tentar entrar na Home antiga, 
            // nós redirecionamos automaticamente para a nossa Galeria oficial
            return RedirectToAction("Index", "Galeria");
        }
    }
}