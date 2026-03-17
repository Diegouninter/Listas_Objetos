using System;
using System.Collections.Generic;
using System.Linq;
using Listas_Objetos.Clases;   

namespace Listas_Objetos
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Libro> libros = DAtros_Prueba.ObtenerLibros();
            List<Prestamo> prestamos = DAtros_Prueba.ObtenerPrestamos();

            int opcion;
            do
            {
                Console.WriteLine("=== SISTEMA DE BIBLIOTECA ===");
                Console.WriteLine("1. Ver todos los libros");
                Console.WriteLine("2. Ver libros disponibles");
                Console.WriteLine("3. Ver libros prestados");
                Console.WriteLine("4. Ver todos los préstamos");
                Console.WriteLine("5. Ver préstamos activos");
                Console.WriteLine("6. Buscar libros por título");
                Console.WriteLine("7. Buscar libros por autor");
                Console.WriteLine("8. Buscar préstamos por usuario");
                Console.WriteLine("9. Salir");
                Console.Write("Seleccione una opción: ");
                opcion = int.Parse(Console.ReadLine());

                switch (opcion)
                {
                    case 1:
                        libros.ForEach(l => l.MostrarInfo());
                        break;
                    case 2:
                        libros.Where(l => l.Disponible).ToList().ForEach(l => l.MostrarInfo());
                        break;
                    case 3:
                        libros.Where(l => !l.Disponible).ToList().ForEach(l => l.MostrarInfo());
                        break;
                    case 4:
                        prestamos.ForEach(p => p.MostrarInfo());
                        break;
                    case 5:
                        prestamos.Where(p => p.FechaDevolucion == null).ToList().ForEach(p => p.MostrarInfo());
                        break;
                    case 6:
                        Console.Write("Ingrese título: ");
                        string titulo = Console.ReadLine();
                        libros.Where(l => l.Titulo.ToLower().Contains(titulo.ToLower()))
                              .ToList().ForEach(l => l.MostrarInfo());
                        break;
                    case 7:
                        Console.Write("Ingrese autor: ");
                        string autor = Console.ReadLine();
                        libros.Where(l => l.Autor.ToLower().Contains(autor.ToLower()))
                              .ToList().ForEach(l => l.MostrarInfo());
                        break;
                    case 8:
                        Console.Write("Ingrese nombre de usuario: ");
                        string usuario = Console.ReadLine();
                        prestamos.Where(p => p.NombreUsuario.ToLower().Contains(usuario.ToLower()))
                                 .ToList().ForEach(p => p.MostrarInfo());
                        break;
                }

                Console.WriteLine();
            } while (opcion != 9);
        }
    }
}
