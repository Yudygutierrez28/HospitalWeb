using Microsoft.AspNetCore.Mvc;
using HospitalWeb.Models;
using HospitalWeb.DataStructures;

namespace HospitalWeb.Controllers
{
    public class MedicosController : Controller
    {
        private static HashTable<Medico> _medicos = new HashTable<Medico>(20);

        public IActionResult Index()
        {
            var lista = _medicos.GetAll();
            return View(lista);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Medico medico)
        {
            _medicos.Insert(medico);
            return RedirectToAction("Index");
        }
    }
}

