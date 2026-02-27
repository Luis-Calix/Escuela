using Escuela.Interface;
using Escuela.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Escuela.Repository
{
    public class ClasesRepositoy : IClasesRepository
    {
        public List<Asignaturas> asignaturas = new List<Asignaturas>();
        public List<Asignaturas> GetAllAsignaturas()
        {
            asignaturas.Add(new Asignaturas("Filosofía","clase General","Ing Industrial"));
            asignaturas.Add(new Asignaturas("Expresión Oral y Escrita", "clase General", "Psicologia"));
            asignaturas.Add(new Asignaturas("Programacion Estructurada II", "Clase de Carrera", "Ing Ciencias de la Computación"));
            asignaturas.Add(new Asignaturas("Redes II", "Clase Carrera", "Ing Ciencias de la Computación"));
            asignaturas.Add(new Asignaturas("Física", "Clase General", "Ing Electrónica"));
            asignaturas.Add(new Asignaturas("Calculo II", "Clase General", "Ing Civil"));


            return asignaturas;
        }
    }
    }

