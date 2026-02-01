namespace SeguriBarrio.ViewModels
{
    public class DashboardViewModel
    {
        // Tarjetas (KPIs)
        public int TotalEventos { get; set; }
        public int TotalAlertas { get; set; }
        public int EventosHoy { get; set; }
        public int AlertasHoy { get; set; }

        // Tablas / Listados
        public List<KeyValuePair<string, int>> EventosPorTipoAlerta { get; set; } = new();
        public List<KeyValuePair<string, int>> AlertasPorBarrioTop5 { get; set; } = new();
        public List<KeyValuePair<string, int>> EventosUltimos7Dias { get; set; } = new();
    }
}
