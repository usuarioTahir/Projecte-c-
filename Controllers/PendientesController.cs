using GameVault.Services;
using Microsoft.AspNetCore.Mvc;

namespace GameVault.Controllers
{
    public class PendientesController : Controller
    {
        private readonly JuegoService _service;

        public PendientesController(JuegoService service)
        {
            _service = service;
        }

        public IActionResult Index()
        {
            var pendientes = _service.ObtenerPendientes();
            return View(pendientes);
        }

        [HttpPost]
        public IActionResult Eliminar(int id)
        {
            _service.EliminarPendiente(id);
            return RedirectToAction("Index");
        }
    }
}