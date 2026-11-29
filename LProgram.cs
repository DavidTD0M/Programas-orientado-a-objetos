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
//Persona#2
class Program
{
    static void Main()
    {
        // Solicitar la cantidad de libros
        Console.Write("¿Cuantos libros desea registrar?: ");
        int cantidadLibros = int.Parse(Console.ReadLine());

        // Crear el arreglo de objetos tipo Libros
        Libros[] biblioteca = new Libros[cantidadLibros];

        Console.WriteLine("\nSe ha creado el arreglo para registrar " + cantidadLibros + " libros.");

        // Los datos de cada libro serán registrados por la Persona 3
    }
}
