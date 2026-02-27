using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Escuela.Model
{
    public class Asignaturas
    {
        public string name { get; set; }

        public string description { get; set; }

        public string carreer { get; set; }


        public Asignaturas(string n, string d, string c)
        {
            name = n;
            description = d;
            carreer = c;
        }
    }
}
