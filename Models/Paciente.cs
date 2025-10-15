using System;
using System.ComponentModel.DataAnnotations;

namespace HospitalWeb.Models
{
    public class Paciente
    {
        public int Id { get; set; }

        [Required]
        public string Nombre { get; set; }

        [Required]
        public int Edad { get; set; }

        [Required]
        public string Diagnostico { get; set; }

        [Required]
        public DateTime FechaRegistro { get; set; } = DateTime.Now;
    }
}
