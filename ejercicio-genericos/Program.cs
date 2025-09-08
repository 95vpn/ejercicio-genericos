using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ejercicio_genericos
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*
            AlmacenEmpleados<Director> empleados = new AlmacenEmpleados<Director>(3);

            empleados.Agregar(new Director(4500));
            empleados.Agregar(new Director(4500));
            empleados.Agregar(new Director(4500));
            */
            AlmacenEmpleados<Secretaria> empleados = new AlmacenEmpleados<Secretaria>(3);

            empleados.Agregar(new Secretaria(4500));
            empleados.Agregar(new Secretaria(4500));
            empleados.Agregar(new Secretaria(4500));
        }
    }
}
