using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ejercicio_genericos
{
    public class Electricista : IParaEmpleados
    {
        public Electricista(double salario) 
        {
            this.salario = salario;
        }

        private double salario;

        public double GetSalario()
        {
            return salario;
        }
    }
}
