using Microsoft.AspNetCore.Mvc;
using CooperativaElProgreso.Models;

namespace CooperativaElProgreso.Controllers
{
    public class SolicitudesController : Controller
    {
        // Almacenamiento en memoria (se mantiene mientras la app esté corriendo)
        private static readonly List<SolicitudCredito> _solicitudes = new()
        {
            new SolicitudCredito { Id = 1, Socio = "Juan Pérez Mamani", CedulaIdentidad = "6543210", IngresoMensual = 4500, TipoCredito = "Consumo", MontoSolicitado = 15000, PlazoMeses = 12, AceptaCondiciones = true },
            new SolicitudCredito { Id = 2, Socio = "María Elena Quispe", CedulaIdentidad = "87654321", IngresoMensual = 6000, TipoCredito = "Vivienda", MontoSolicitado = 40000, PlazoMeses = 36, Garante = "Carlos López", AceptaCondiciones = true }
        };

        // GET: /Solicitudes (Listado + Filtro + Total al pie)
        public IActionResult Index(string? tipoFiltro)
        {
            var lista = _solicitudes.AsEnumerable();

            if (!string.IsNullOrEmpty(tipoFiltro) && tipoFiltro != "Todos")
            {
                lista = lista.Where(s => s.TipoCredito == tipoFiltro);
            }

            ViewBag.TipoFiltro = tipoFiltro ?? "Todos";
            ViewBag.TotalSolicitado = lista.Sum(s => s.MontoSolicitado);
            return View(lista.ToList());
        }

        // GET: /Solicitudes/Create
        public IActionResult Create()
        {
            return View(new SolicitudCredito());
        }

        // POST: /Solicitudes/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(SolicitudCredito solicitud)
        {
            if (ModelState.IsValid)
            {
                solicitud.Id = _solicitudes.Count > 0 ? _solicitudes.Max(s => s.Id) + 1 : 1;
                _solicitudes.Add(solicitud);
                return RedirectToAction(nameof(Index));
            }
            // Si hay errores, devuelve la vista manteniendo lo escrito
            return View(solicitud);
        }
    }
}
