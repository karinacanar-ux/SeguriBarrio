using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SeguriBarrio.Data;
using SeguriBarrio.ViewModels;

namespace SeguriBarrio.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly SeguriBarrioContext _context;

        public DashboardController(SeguriBarrioContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var hoy = DateTime.Today;
            var inicio7dias = hoy.AddDays(-6); // hoy + 6 días atrás = 7 días

            // KPIs
            var totalEventos = await _context.Evento.CountAsync();
            var totalAlertas = await _context.Alerta.CountAsync();

            var eventosHoy = await _context.Evento
                .CountAsync(e => e.FechaEvento >= hoy && e.FechaEvento < hoy.AddDays(1));

            var alertasHoy = await _context.Alerta
                .CountAsync(a => a.FechaHora >= hoy && a.FechaHora < hoy.AddDays(1));

            // Eventos por Tipo de Alerta (Evento -> Alerta -> TipoAlerta)
            var eventosPorTipoAlerta = await _context.Evento
                .Include(e => e.Alerta)
                .Where(e => e.Alerta != null)
                .GroupBy(e => e.Alerta!.TipoAlerta)
                .Select(g => new { Tipo = g.Key, Total = g.Count() })
                .OrderByDescending(x => x.Total)
                .ToListAsync();

            // Top 5 barrios con más alertas (Alerta -> Usuario -> Barrio)
            var alertasPorBarrioTop5 = await _context.Alerta
                .Include(a => a.Usuario)
                .ThenInclude(u => u.Barrio)
                .Where(a => a.Usuario != null && a.Usuario.Barrio != null)
                .GroupBy(a => a.Usuario!.Barrio!.Nombre)
                .Select(g => new { Barrio = g.Key, Total = g.Count() })
                .OrderByDescending(x => x.Total)
                .Take(5)
                .ToListAsync();

            // Eventos últimos 7 días (por fecha)
            var eventosUltimos7DiasRaw = await _context.Evento
                .Where(e => e.FechaEvento >= inicio7dias && e.FechaEvento < hoy.AddDays(1))
                .GroupBy(e => e.FechaEvento.Date)
                .Select(g => new { Fecha = g.Key, Total = g.Count() })
                .OrderBy(x => x.Fecha)
                .ToListAsync();

            // Asegurar que salgan TODOS los días (aunque no haya eventos)
            var eventosUltimos7Dias = new List<KeyValuePair<string, int>>();
            for (int i = 0; i < 7; i++)
            {
                var fecha = inicio7dias.AddDays(i);
                var encontrado = eventosUltimos7DiasRaw.FirstOrDefault(x => x.Fecha == fecha);
                eventosUltimos7Dias.Add(new KeyValuePair<string, int>(fecha.ToString("dd/MM"), encontrado?.Total ?? 0));
            }

            var vm = new DashboardViewModel
            {
                TotalEventos = totalEventos,
                TotalAlertas = totalAlertas,
                EventosHoy = eventosHoy,
                AlertasHoy = alertasHoy,

                EventosPorTipoAlerta = eventosPorTipoAlerta
                    .Select(x => new KeyValuePair<string, int>(x.Tipo ?? "Sin tipo", x.Total))
                    .ToList(),

                AlertasPorBarrioTop5 = alertasPorBarrioTop5
                    .Select(x => new KeyValuePair<string, int>(x.Barrio ?? "Sin barrio", x.Total))
                    .ToList(),

                EventosUltimos7Dias = eventosUltimos7Dias
            };

            return View(vm);
        }
    }
}
