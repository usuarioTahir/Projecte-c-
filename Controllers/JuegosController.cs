using GameVault.Models;
using GameVault.Services;
using Microsoft.AspNetCore.Mvc;

namespace GameVault.Controllers
{
    public class JuegosController : Controller
    {
        private readonly JuegoService _service;

        public JuegosController(JuegoService service)
        {
            _service = service;
        }

        public IActionResult Index(string? titulo, string? genero, string? plataforma)
        {
            var juegos = _service.Filtrar(titulo, genero, plataforma);
            ViewBag.Generos = _service.ObtenerGeneros();
            ViewBag.Plataformas = _service.ObtenerPlataformas();
            ViewBag.FiltroTitulo = titulo;
            ViewBag.FiltroGenero = genero;
            ViewBag.FiltroPlatforma = plataforma;
            return View(juegos);
        }

        public IActionResult Detalle(int id)
        {
            var juego = _service.ObtenerPorId(id);
            if (juego == null) return NotFound();
            _service.RegistrarVisita(juego);
            return View(juego);
        }

        public IActionResult Crear()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Crear(Juego juego)
        {
            var notaStr = juego.Nota.ToString();
            if (!_service.ValidarNota(notaStr))
            {
                ModelState.AddModelError("Nota", "La nota debe ser un número entre 0 y 10 (ej: 8.5)");
                return View(juego);
            }

            if (!string.IsNullOrEmpty(juego.UrlPortada) && !_service.ValidarUrl(juego.UrlPortada))
            {
                ModelState.AddModelError("UrlPortada", "La URL de la portada no es válida");
                return View(juego);
            }

            juego.Titulo = _service.NormalizarTitulo(juego.Titulo);
            _service.Insertar(juego);
            return RedirectToAction("Index");
        }

        public IActionResult Editar(int id)
        {
            var juego = _service.ObtenerPorId(id);
            if (juego == null) return NotFound();
            return View(juego);
        }

        [HttpPost]
        public IActionResult Editar(Juego juego)
        {
            juego.Titulo = _service.NormalizarTitulo(juego.Titulo);
            _service.Actualizar(juego);
            return RedirectToAction("Detalle", new { id = juego.Id });
        }

        [HttpPost]
        public IActionResult Eliminar(int id)
        {
            _service.Eliminar(id);
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult MarcarEstado(int id, string estado)
        {
            _service.MarcarEstado(id, estado);
            return RedirectToAction("Detalle", new { id });
        }

        [HttpPost]
        public IActionResult AgregarPendiente(int id)
        {
            _service.AgregarPendiente(id);
            return RedirectToAction("Detalle", new { id });
        }
    }
}