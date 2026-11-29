using System;

class Program
{
   
    
}

public class Libros
{
    // Propiedades
    public int Codigo { get; set; }
    public string Titulo { get; set; }
    public string Autor { get; set; }
    public int Anio { get; set; }
    public string Editorial { get; set; }
    public int NumeroPaginas { get; set; }

   
    public Libros()
    {
    }

    // Constructor con parámetros
    public Libros(int codigo, string titulo, string autor, int anio, string editorial, int numeroPaginas)
    {
        Codigo = codigo;
        Titulo = titulo;
        Autor = autor;
        Anio = anio;
        Editorial = editorial;
        NumeroPaginas = numeroPaginas;
    }

    
}