using GameVault.Services;
using Microsoft.AspNetCore.Mvc;

namespace GameVault.Controllers
{
    public class EstadisticasController : Controller
    {
        private readonly JuegoService _service;

        public EstadisticasController(JuegoService service)
        {
            _service = service;
        }

        public IActionResult Index()
        {
            ViewBag.PorcentajeCompletados = _service.PorcentajeCompletados();
            ViewBag.TotalHoras = _service.TotalHoras();
            ViewBag.NotaMedia = _service.NotaMedia();
            ViewBag.GeneroFavorito = _service.GeneroFavorito();
            ViewBag.PlataformaFavorita = _service.PlataformaFavorita();
            ViewBag.Top5 = _service.Top5();

            var (plataformas, generos, matriz) = _service.ObtenerMatriz();
            ViewBag.Plataformas = plataformas;
            ViewBag.Generos = generos;
            ViewBag.Matriz = matriz;

            return View();
        }
    }
}