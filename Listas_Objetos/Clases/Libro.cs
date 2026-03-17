using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Listas_Objetos.Clases
{
    internal class Libro
    {

        public int Id { get; set; }
        public string Titulo { get; set; }
        public string Autor { get; set; }
        public int AñoPublicacion { get; set; }
        public bool Disponible { get; set; }

        public Libro(int id, string titulo, string autor, int añoPublicacion, bool disponible)
        {
            Id = id;
            Titulo = titulo;
            Autor = autor;
            AñoPublicacion = añoPublicacion;
            Disponible = disponible;
        }

        public void MostrarInfo()
        {
            Console.WriteLine($"[{Id}] {Titulo} - {Autor} ({AñoPublicacion}) | {(Disponible ? "Disponible" : "Prestado")}");
        }
    }
}


