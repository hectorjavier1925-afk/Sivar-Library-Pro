using System;

namespace Sivar_Library_pro
{
    // POO: Herencia y Encapsulamiento
    public abstract class Entidad
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public abstract string ObtenerDetalles();
    }

    public class Libro : Entidad
    {
        public string Autor { get; set; }
        public string Genero { get; set; } // Campo nuevo
        public int Anio { get; set; }
        public int CantidadPrestamos { get; set; }
        public override string ObtenerDetalles() => $"{Nombre} | {Genero} | {Autor}";
    }

    public class Usuario : Entidad
    {
        public string DUI { get; set; }
        public override string ObtenerDetalles() => $"{Nombre} | DUI: {DUI}";
    }

    public class Prestamo
    {
        public string LibroNombre { get; set; }
        public string UsuarioNombre { get; set; }
        public string Fecha { get; set; }
        public string Estado { get; set; }
    }
}