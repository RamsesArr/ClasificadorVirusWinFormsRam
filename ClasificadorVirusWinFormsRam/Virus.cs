using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClasificadorVirusWinFormsRam
{
        public class Virus
        {
            public string Nombre { get; set; }
            public string Tipo { get; set; }
            public string Propagacion { get; set; }
            public string Accion { get; set; }

            public Virus(string nombre, string tipo, string propagacion, string accion)
            {
                Nombre = nombre;
                Tipo = tipo;
                Propagacion = propagacion;
                Accion = accion;
            }
        }
    }



