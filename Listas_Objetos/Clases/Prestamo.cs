using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Listas_Objetos.Clases
{
    public class Prestamo
    {
        public int Id { get; set; }
        public int IdLibro { get; set; }
        public string NombreUsuario { get; set; }
        public DateTime FechaPrestamo { get; set; }
        public DateTime? FechaDevolucion { get; set; }

        public Prestamo(int id, int idLibro, string nombreUsuario, DateTime fechaPrestamo)
        {
            Id = id;
            IdLibro = idLibro;
            NombreUsuario = nombreUsuario;
            FechaPrestamo = fechaPrestamo;
            FechaDevolucion = null;
        }

        public void MostrarInfo()
        {
            Console.WriteLine($"Préstamo [{Id}] - Libro {IdLibro} | Usuario: {NombreUsuario} | Fecha: {FechaPrestamo.ToShortDateString()} | Devuelto: {(FechaDevolucion.HasValue ? FechaDevolucion.Value.ToShortDateString() : "No")}");
        }
    }
}

