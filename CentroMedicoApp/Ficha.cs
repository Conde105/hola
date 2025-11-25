using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CentroMedicoApp
{
    public class Consulta
    {
        public int IdConsulta { get; set; }
        public int IdPaciente { get; set; }
        public DateTime FechaConsulta { get; set; }
        public string Medico { get; set; } 
        public string Diagnostico { get; set; }
        public string Prescripciones { get; set; }
        public string Observaciones { get; set; }

        public Consulta()
        {
            FechaConsulta = DateTime.Now;
        }
    }
}