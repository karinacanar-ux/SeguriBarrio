using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SeguriBarrio.Data;
using SeguriBarrio.Models;
using Microsoft.AspNetCore.Authorization;

namespace SeguriBarrio.Controllers
{
    [Authorize(Roles = "Administrador")]
    public class CamarasController : Controller
    {
        private readonly SeguriBarrioContext _context;

        public CamarasController(SeguriBarrioContext context)
        {
            _context = context;
        }

        // GET: Camaras
        public async Task<IActionResult> Index()
        {
            var seguriBarrioContext = _context.Camara.Include(c => c.Barrio);
            return View(await seguriBarrioContext.ToListAsync());
        }

        // GET: Camaras/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var camara = await _context.Camara
                .Include(c => c.Barrio)
                .FirstOrDefaultAsync(m => m.CamaraId == id);
            if (camara == null)
            {
                return NotFound();
            }

            return View(camara);
        }

        // GET: Camaras/Create
        public IActionResult Create()
        {
            ViewData["BarrioId"] = new SelectList(_context.Barrio, "BarrioId", "Nombre");
            return View();
        }

        

        // POST: Camaras/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("CamaraId,Ubicacion,Estado,FechaInstalacion,BarrioId")] Camara camara)
        {
            if (ModelState.IsValid)
            {
                _context.Add(camara);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["BarrioId"] = new SelectList(_context.Barrio, "BarrioId", "Nombre", camara.BarrioId);
            return View(camara);
        }

        // GET: Camaras/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var camara = await _context.Camara.FindAsync(id);
            if (camara == null)
            {
                return NotFound();
            }
            ViewData["BarrioId"] = new SelectList(_context.Barrio, "BarrioId", "Ciudad", camara.BarrioId);
            return View(camara);
        }

        // POST: Camaras/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("CamaraId,Ubicacion,Estado,FechaInstalacion,BarrioId")] Camara camara)
        {
            if (id != camara.CamaraId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(camara);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CamaraExists(camara.CamaraId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["BarrioId"] = new SelectList(_context.Barrio, "BarrioId", "Ciudad", camara.BarrioId);
            return View(camara);
        }

        // GET: Camaras/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var camara = await _context.Camara
                .Include(c => c.Barrio)
                .FirstOrDefaultAsync(m => m.CamaraId == id);
            if (camara == null)
            {
                return NotFound();
            }

            return View(camara);
        }

        // POST: Camaras/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var camara = await _context.Camara.FindAsync(id);
            if (camara != null)
            {
                _context.Camara.Remove(camara);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CamaraExists(int id)
        {
            return _context.Camara.Any(e => e.CamaraId == id);
        }
    }
}
