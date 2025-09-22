using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Diccionarios
{
    internal class Acciones
    {

        public string Nombre { get; set; }
        public int Matricula { get; set; }  


        private Dictionary <int , string> studentsDictionary = new Dictionary <int , string>(); 

        public void Addstudent()
        {
            Console.WriteLine("Dame Matricula");
            int matriucula = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Dame Nombre");
            string nombre = Console.ReadLine();
            studentsDictionary.Add(matriucula, nombre);
        }   

        public void RemoverMatricula(int matricula)
        {
            if (studentsDictionary.Remove(matricula))
                Console.WriteLine("Matrícula eliminada correctamente.");
            else
                Console.WriteLine("La matrícula no existe.");
        }

        public void ActualizarMatricula(int matricula, string nuevoNombre)
        {
            if (studentsDictionary.ContainsKey(matricula))
            {
                studentsDictionary[matricula] = nuevoNombre;
                Console.WriteLine("Nombre actualizado correctamente.");
            }
            else
            {
                Console.WriteLine("La matrícula no existe.");
            }
        }

        public void Mostrar()
        {
            foreach (var estudiante in studentsDictionary)
            {
                Console.WriteLine($"Matrícula: {estudiante.Key}, Nombre: {estudiante.Value}");
            }
        }

        public void Buscar(int matricula)
        {
            if (studentsDictionary.TryGetValue(matricula, out string nombre))
                Console.WriteLine($"Matrícula: {matricula}, Nombre: {nombre}");
            else
                Console.WriteLine("La matrícula no existe.");
        }

        public int Contar()
        {
            return studentsDictionary.Count;
        }
    }
}
