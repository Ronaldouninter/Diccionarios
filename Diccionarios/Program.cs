using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Diccionarios
{
    internal class Program
    {
      
        static void Main(string[] args)
        {
          
            Acciones acciones = new Acciones();
            while (true)
            {
                switch (Menu())
                {
                    case 1:
                        acciones.Addstudent();
                        break;
                        
                    case 2:
                        Console.WriteLine("Dame la matricula a eliminar");
                        int matriculaEliminar = Convert.ToInt32(Console.ReadLine());
                        acciones.RemoverMatricula(matriculaEliminar);
                        break;

                    case 3:
                        Console.WriteLine("Dame la matricula a actualizar");
                        int matriculaActualizar = Convert.ToInt32(Console.ReadLine());
                        Console.WriteLine("Dame el nuevo nombre");
                        string nuevoNombre = Console.ReadLine();
                        acciones.ActualizarMatricula(matriculaActualizar, nuevoNombre);
                        break;

                    case 4:
                        acciones.Mostrar();
                        break;

                    case 5:
                        Console.WriteLine("Dame la matricula a buscar");
                        int matriculaBuscar = Convert.ToInt32(Console.ReadLine());
                        acciones.Buscar(matriculaBuscar);
                        break;

                    case 6:
                        return;  
                    default:
                        break;
                }
            }
        }
      static int Menu()
        {
            Console.WriteLine("---Menu---");
            Console.WriteLine("1. Agregar estudiante");
            Console.WriteLine("2. Eliminar estudiante por Matricula");
            Console.WriteLine("3. Actualizar estudiante por Matricula");
            Console.WriteLine("4. Mostrar estudiantes");
            Console.WriteLine("5. Buscar estudiante");
            Console.WriteLine("6. Salir");
            int opcion = Convert.ToInt32(Console.ReadLine());
            return opcion;

        }
    }
}
