using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Listas_Objetos.Clases
{
    internal class DAtros_Prueba
    {
        public static List<Libro> ObtenerLibros()
        {
            return new List<Libro>
            {
                new Libro(1, "Cien Años de Soledad", "Gabriel García Márquez", 1967, true),
                new Libro(2, "Don Quijote de la Mancha", "Miguel de Cervantes", 1605, false),
                new Libro(3, "La Ciudad y los Perros", "Mario Vargas Llosa", 1963, true),
                new Libro(4, "Pedro Páramo", "Juan Rulfo", 1955, false),
                new Libro(5, "Rayuela", "Julio Cortázar", 1963, true),
                new Libro(6, "El Aleph", "Jorge Luis Borges", 1949, true)
            };
        }

        public static List<Prestamo> ObtenerPrestamos()
        {
            return new List<Prestamo>
            {
                new Prestamo(1, 2, "Ana López", DateTime.Now.AddDays(-10)) { FechaDevolucion = DateTime.Now.AddDays(-2) },
                new Prestamo(2, 4, "Carlos Pérez", DateTime.Now.AddDays(-5)), 
                new Prestamo(3, 2, "María Gómez", DateTime.Now.AddDays(-20)) { FechaDevolucion = DateTime.Now.AddDays(-5) },
                new Prestamo(4, 1, "Luis Torres", DateTime.Now.AddDays(-3)), 
                new Prestamo(5, 5, "Sofía Ramírez", DateTime.Now.AddDays(-1)) 
            };
        }
    }
}


