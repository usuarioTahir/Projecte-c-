using GameVault.Models;
using GameVault.Services;
using Microsoft.AspNetCore.Mvc;

namespace GameVault.Controllers
{
    public class JuegosController : Controller
    {
        private readonly JuegoService _service;
        private readonly RawgService _rawg;

        public JuegosController(JuegoService service, RawgService rawg)
        {
            _service = service;
            _rawg = rawg;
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
        public IActionResult Crear(Juego juego, string? plataformaDescarga, double tamanyoGB,
                                   string? estadoDisco, bool tieneEstuche, string? edicion, bool esDigital)
        {
            var notaStr = juego.Nota.ToString();
            if (!_service.ValidarNota(notaStr))
            {
                ModelState.AddModelError("Nota", "La nota debe ser un número entre 0 y 10 (ej: 8.5)");
                return View(juego);
            }

            juego.Titulo = _service.NormalizarTitulo(juego.Titulo);

            if (esDigital)
            {
                var jd = new JuegoDigital
                {
                    Titulo = juego.Titulo,
                    Desarrollador = juego.Desarrollador,
                    FechaLanzamiento = juego.FechaLanzamiento,
                    Plataforma = juego.Plataforma,
                    Genero = juego.Genero,
                    Nota = juego.Nota,
                    HorasJugadas = juego.HorasJugadas,
                    Estado = juego.Estado,
                    UrlPortada = juego.UrlPortada,
                    PlataformaDescarga = plataformaDescarga ?? "",
                    TamanyoGB = tamanyoGB
                };
                _service.Insertar(jd);
            }
            else
            {
                var jf = new JuegoFisico
                {
                    Titulo = juego.Titulo,
                    Desarrollador = juego.Desarrollador,
                    FechaLanzamiento = juego.FechaLanzamiento,
                    Plataforma = juego.Plataforma,
                    Genero = juego.Genero,
                    Nota = juego.Nota,
                    HorasJugadas = juego.HorasJugadas,
                    Estado = juego.Estado,
                    UrlPortada = juego.UrlPortada,
                    EstadoDisco = estadoDisco ?? "Bueno",
                    TieneEstuche = tieneEstuche,
                    Edicion = edicion ?? "Estándar"
                };
                _service.Insertar(jf);
            }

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