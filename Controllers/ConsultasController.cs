using Microsoft.AspNetCore.Mvc;
using HospitalWeb.Models;
using HospitalWeb.DataStructures;

namespace HospitalWeb.Controllers
{
    public class ConsultasController : Controller
    {
        private static DoublyLinkedList<Consulta> _historial = new DoublyLinkedList<Consulta>();

        public IActionResult Index()
        {
            var lista = _historial.ToList();
            return View(lista);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Consulta consulta)
        {
            _historial.AddLast(consulta);
            return RedirectToAction("Index");
        }
    }
}
