using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CentroMedicoApp
{
    public class Medicos
    {
        public int IdMedico { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string Dni { get; set; }
        public string Especialidad { get; set; }
        public string Telefono { get; set; }
        public string Email { get; set; }

        public Medicos(string nombre, string apellido, string dni, string especialidad, string telefono, string email)
        {
            Nombre = nombre;
            Apellido = apellido;
            Dni = dni;
            Especialidad = especialidad;
            Telefono = telefono;
            Email = email;
        }
    }
}
