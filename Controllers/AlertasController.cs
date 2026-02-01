using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SeguriBarrio.Data;
using SeguriBarrio.Models;

namespace SeguriBarrio.Controllers
{
    [Authorize]
    public class AlertasController : Controller
    {
        private readonly SeguriBarrioContext _context;

        public AlertasController(SeguriBarrioContext context)
        {
            _context = context;
        }

        // GET: Alertas
        public async Task<IActionResult> Index()
        {
            var alertas = _context.Alerta
                .Include(a => a.Usuario);

            return View(await alertas.ToListAsync());
        }

        // GET: Alertas/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var alerta = await _context.Alerta
                .Include(a => a.Usuario)
                .FirstOrDefaultAsync(m => m.AlertaId == id);

            if (alerta == null)
                return NotFound();

            return View(alerta);
        }

        // GET: Alertas/Create
        public IActionResult Create()
        {
            // Catálogo (tipo "tabla") de tipos de alerta
            ViewBag.TiposAlerta = new List<string>
            {
                 "Robo",
                 "Libadores en la vía pública",
                 "Consumo de estupefacientes",
                 "Venta de estupefacientes",
                 "Escándalo en la vía pública",
                 "Mal estacionados",
                 "Emergencias"
          };

            // Fecha automática por defecto
            var alerta = new Alerta
            {
                FechaHora = DateTime.Now
            };

            return View(alerta);
        }


        // POST: Alertas/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("AlertaId,TipoAlerta,Descripcion,FechaHora")] Alerta alerta)
        {
            // Volvemos a cargar el catálogo si hay error de validación
            ViewBag.TiposAlerta = new List<string>
                 {
                      "Robo",
                      "Libadores en la vía pública",
                      "Consumo de estupefacientes",
                      "Venta de estupefacientes",
                      "Escándalo en la vía pública",
                      "Mal estacionados",
                      "Emergencias"
                  };



            // 1) UsuarioId automático: buscamos en tabla Usuario por el email del claim
            var email = User.Identity?.Name;

            if (string.IsNullOrWhiteSpace(email))
            {
                ModelState.AddModelError("", "No se pudo identificar tu usuario. Vuelve a iniciar sesión.");
                return View(alerta);
            }

            var usuario = await _context.Usuario.FirstOrDefaultAsync(u => u.Email == email);

            if (usuario == null)
            {
                ModelState.AddModelError("", "No se encontró un vecino registrado con tu correo. Regístrate como vecino primero.");
                return View(alerta);
            }

            alerta.UsuarioId = usuario.UsuarioId;


            // 2) FechaHora automática (recomendado)
            alerta.FechaHora = DateTime.Now;

            // Nota: Usamos Descripcion como "Ubicación" para no cambiar BD
            if (ModelState.IsValid)
            {
                _context.Add(alerta);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            return View(alerta);
        }


        // GET: Alertas/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var alerta = await _context.Alerta.FindAsync(id);
            if (alerta == null)
                return NotFound();

            ViewData["UsuarioId"] = new SelectList(_context.Usuario, "UsuarioId", "Apellido", alerta.UsuarioId);
            return View(alerta);
        }

        // POST: Alertas/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("AlertaId,TipoAlerta,Descripcion,FechaHora,UsuarioId")] Alerta alerta)
        {
            if (id != alerta.AlertaId)
                return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(alerta);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!AlertaExists(alerta.AlertaId))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }

            ViewData["UsuarioId"] = new SelectList(_context.Usuario, "UsuarioId", "Apellido", alerta.UsuarioId);
            return View(alerta);
        }

        // GET: Alertas/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var alerta = await _context.Alerta
                .Include(a => a.Usuario)
                .FirstOrDefaultAsync(m => m.AlertaId == id);

            if (alerta == null)
                return NotFound();

            return View(alerta);
        }

        // POST: Alertas/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var alerta = await _context.Alerta.FindAsync(id);
            if (alerta != null)
            {
                _context.Alerta.Remove(alerta);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        private bool AlertaExists(int id)
        {
            return _context.Alerta.Any(e => e.AlertaId == id);
        }
    }
}

