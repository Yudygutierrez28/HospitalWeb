using Microsoft.AspNetCore.Mvc;
using HospitalWeb.Data; // Tu DbContext
using System.Linq;
using System;

namespace HospitalWeb.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            // 📌 Total de pacientes registrados
            ViewBag.TotalPacientes = _context.Pacientes.Count();

            // 📌 Citas registradas para hoy
            ViewBag.CitasHoy = _context.Citas
                .Count(c => c.Fecha.Date == DateTime.Today);

            // 📌 Total de médicos activos
            ViewBag.TotalMedicos = _context.Medicos.Count();

            // 📌 Consultas realizadas hoy
            ViewBag.ConsultasHoy = _context.Consultas
                .Count(c => c.Fecha.Date == DateTime.Today);

            // 📊 Pacientes registrados por día de la semana
            var pacientesPorDia = _context.Pacientes
                .GroupBy(p => p.FechaRegistro.DayOfWeek)
                .Select(g => new
                {
                    Dia = g.Key.ToString(),
                    Cantidad = g.Count()
                }).ToList();

            // 📊 Citas registradas por día de la semana
            var citasPorDia = _context.Citas
                .GroupBy(c => c.Fecha.DayOfWeek)
                .Select(g => new
                {
                    Dia = g.Key.ToString(),
                    Cantidad = g.Count()
                }).ToList();

            // Se envían a la vista
            ViewBag.PacientesData = pacientesPorDia;
            ViewBag.CitasData = citasPorDia;

            return View();
        }
    }
}
