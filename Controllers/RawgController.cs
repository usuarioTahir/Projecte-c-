using GameVault.Models;
using GameVault.Services;
using Microsoft.AspNetCore.Mvc;

namespace GameVault.Controllers
{
    public class RawgController : Controller
    {
        private readonly RawgService _rawg;
        private readonly JuegoService _juegos;

        public RawgController(RawgService rawg, JuegoService juegos)
        {
            _rawg = rawg;
            _juegos = juegos;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Buscar(string query)
        {
            var resultados = await _rawg.BuscarJuegos(query);
            ViewBag.Query = query;
            return View("Index", resultados);
        }

        [HttpPost]
        public IActionResult Importar(string titulo, string urlPortada, double nota, string plataformas)
        {
            var juego = new Juego
            {
                Titulo = _juegos.NormalizarTitulo(titulo),
                UrlPortada = urlPortada,
                Nota = nota,
                Plataforma = plataformas.Split(",").FirstOrDefault() ?? "",
                Estado = "SinEmpezar",
                Genero = "Sin clasificar",
                Desarrollador = "Desconocido"
            };

            _juegos.Insertar(juego);
            return RedirectToAction("Index", "Juegos");
        }
    }
}