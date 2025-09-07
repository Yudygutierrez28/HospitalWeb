using System;

namespace HospitalWeb.Models
{
    public class Cita
    {
        public int Id { get; set; }
        public int PacienteId { get; set; }
        public int MedicoId { get; set; }
        public DateTime Fecha { get; set; }
        public int Prioridad { get; set; } // 1 = Urgente, 2 = Normal
    }
}

