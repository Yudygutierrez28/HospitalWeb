using System.Collections.Generic;
using HospitalWeb.Models;

namespace HospitalWeb.DataStructures
{
    public class PriorityQueue
    {
        private List<Cita> lista = new List<Cita>();

        public void Enqueue(Cita cita)
        {
            lista.Add(cita);
            lista.Sort((x, y) => x.Prioridad.CompareTo(y.Prioridad));
        }

        public List<Cita> GetAll()
        {
            return lista;
        }
    }
}
