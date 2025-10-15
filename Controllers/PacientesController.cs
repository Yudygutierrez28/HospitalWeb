using Microsoft.AspNetCore.Mvc;
using HospitalWeb.Models;
using HospitalWeb.DataStructures;
using HospitalWeb.Data;
using System.Linq;

namespace HospitalWeb.Controllers
{
    public class PacientesController : Controller
    {
        private readonly ApplicationDbContext _context;

        // Estructuras de datos
        private static HashTable<Paciente> _pacientes = new HashTable<Paciente>(20);
        private static Trie _trie = new Trie();

        // Inyectamos el DbContext
        public PacientesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Mostrar pacientes (desde la BD)
        public IActionResult Index()
        {
            var lista = _context.Pacientes.ToList();

            // Sincronizamos la BD con la HashTable y el Trie
            foreach (var paciente in lista)
            {
                _pacientes.Insert(paciente);
                _trie.Insert(paciente.Nombre);
            }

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
            if (ModelState.IsValid)
            {
                // Insertar en la HashTable
                _pacientes.Insert(paciente);

                // Insertar en el Trie
                _trie.Insert(paciente.Nombre);

                // Guardar en la BD
                _context.Pacientes.Add(paciente);
                _context.SaveChanges();

                return RedirectToAction("Index");
            }

            return View(paciente);
        }

        // Buscar pacientes por nombre usando Trie
        [HttpGet]
        public IActionResult BuscarPorNombre(string nombre)
        {
            if (string.IsNullOrEmpty(nombre))
            {
                return Json(new List<string>());
            }

            var resultados = _trie.SearchByPrefix(nombre);
            return Json(resultados);
        }
    }
}
