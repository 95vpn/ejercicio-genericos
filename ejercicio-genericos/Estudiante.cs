using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ejercicio_genericos
{
    public class Estudiante
    {
        public Estudiante(double edad) 
        { 
            this.edad = edad;
        
        }

        public double GetEdad()
        {
            return edad;
        }

        private double edad;
    }

}
