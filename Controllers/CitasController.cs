using Microsoft.AspNetCore.Mvc;
using HospitalWeb.Models;
using HospitalWeb.DataStructures;

namespace HospitalWeb.Controllers
{
    public class CitasController : Controller
    {
        private static PriorityQueue _citas = new PriorityQueue();

        public IActionResult Index()
        {
            var lista = _citas.GetAll();
            return View(lista);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Cita cita)
        {
            _citas.Enqueue(cita);
            return RedirectToAction("Index");
        }
    }
}

