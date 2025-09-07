using Microsoft.AspNetCore.Mvc;
using HospitalWeb.Models;
using HospitalWeb.DataStructures;

namespace HospitalWeb.Controllers
{
    public class PacientesController : Controller
    {
        private static HashTable<Paciente> _pacientes = new HashTable<Paciente>(20);

        public IActionResult Index()
        {
            var lista = _pacientes.GetAll();
            return View(lista);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Paciente paciente)
        {
            _pacientes.Insert(paciente);
            return RedirectToAction("Index");
        }
    }
}
