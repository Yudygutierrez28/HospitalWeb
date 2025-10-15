using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;

namespace HospitalWeb.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ChatController : ControllerBase
    {
        [HttpPost]
        public IActionResult Post([FromBody] ChatMessage message)
        {
            if (string.IsNullOrWhiteSpace(message.Text))
                return BadRequest("El mensaje no puede estar vacío.");

            var texto = message.Text.ToLower();
            string respuesta;

            if (texto.Contains("medico") || texto.Contains("médico") || texto.Contains("doctores"))
            {
                respuesta = "Nuestros médicos están disponibles de lunes a viernes de 8 AM a 5 PM. También puedes ver la lista completa en la sección Médicos.";
            }
            else if (texto.Contains("cita") || texto.Contains("agendar"))
            {
                respuesta = "Puedes agendar tus citas desde el menú principal en la sección Citas o llamando al (555) 123-456.";
            }
            else if (texto.Contains("consulta") || texto.Contains("consultas"))
            {
                respuesta = "Las consultas médicas tienen una duración aproximada de 30 minutos. Recuerda llegar 10 minutos antes.";
            }
            else if (texto.Contains("paciente") || texto.Contains("pacientes"))
            {
                respuesta = "Actualmente tenemos registrados más de 120 pacientes. Puedes gestionar pacientes desde la sección Pacientes.";
            }
            else if (texto.Contains("horario") || texto.Contains("laboratorio"))
            {
                respuesta = "El horario de laboratorio es de lunes a sábado de 7 AM a 2 PM.";
            }
            else if (texto.Contains("emergencia") || texto.Contains("urgencia"))
            {
                respuesta = "Para emergencias, dirígete a la entrada principal o llama al número 123 inmediatamente.";
            }
            else if (texto.Contains("contacto") || texto.Contains("teléfono"))
            {
                respuesta = "Puedes comunicarte con atención al cliente al (555) 123-456 para obtener más ayuda.";
            }
            else
            {
                var respuestasGenericas = new[]
                {
                    "Hola, soy el asistente virtual del hospital. ¿Podrías darme más detalles?",
                    "Puedo ayudarte con información sobre médicos, citas, consultas o pacientes.",
                    "No estoy seguro de haber entendido. ¿Podrías reformular tu pregunta?",
                    "Gracias por tu mensaje. Si es algo urgente, contacta al hospital directamente."
                };

                var random = new Random();
                respuesta = respuestasGenericas[random.Next(respuestasGenericas.Length)];
            }

            return Ok(new { respuesta });
        }
    }

    public class ChatMessage
    {
        public string Text { get; set; }
    }
}
