using System;
using System.IO;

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
public class Program
{
    static void Main()
    {
        // Solicitar la cantidad de libros
        Console.Write("¿Cuantos libros desea registrar?: ");
        int cantidadLibros = int.Parse(Console.ReadLine());

        // Crear el arreglo de objetos tipo Libros
        Libros[] biblioteca = new Libros[cantidadLibros];

        Console.WriteLine("\nSe ha creado el arreglo para registrar " + cantidadLibros + " libros.");

        for (int i = 0; i < cantidadLibros; i++)
        {
            Console.WriteLine("\nIngrese los datos del libro {0}:", i + 1);
            Console.WriteLine("--------------------------------------------------");
            Console.Write("Código: ");
            int codigo = int.Parse(Console.ReadLine());
            Console.Write("Título: ");
            string titulo = Console.ReadLine();
            Console.Write("Autor: ");
            string autor = Console.ReadLine();
            Console.Write("Año: ");
            int anio = int.Parse(Console.ReadLine());
            Console.Write("Editorial: ");
            string editorial = Console.ReadLine();
            Console.Write("Número de páginas: ");
            int numeroPaginas = int.Parse(Console.ReadLine());

            // Crear el objeto Libro y asignarlo al arreglo
            biblioteca[i] = new Libros(codigo, titulo, autor, anio, editorial, numeroPaginas);
        }
        Console.WriteLine($"Libros registrados:");
        for (int i = 0; i < cantidadLibros; i++)
        {
            Console.WriteLine($"Libro {i + 1}: {biblioteca[i].Titulo} - {biblioteca[i].Autor} ({biblioteca[i].Anio}) - {biblioteca[i].Editorial} - {biblioteca[i].NumeroPaginas} páginas");
        }

        //Persona#4 - Archivo de texto
        string carpeta = AppDomain.CurrentDomain.BaseDirectory;
        string ruta = Path.Combine(carpeta, "libros.txt");

        using (StreamWriter sw = new StreamWriter(ruta))
        {
            for (int i = 0; i < cantidadLibros; i++)
            {
                sw.WriteLine($"{biblioteca[i].Codigo};{biblioteca[i].Titulo};{biblioteca[i].Autor};{biblioteca[i].Anio};{biblioteca[i].Editorial};{biblioteca[i].NumeroPaginas}");
            }
        }

        if (File.Exists(ruta))
        {
            Console.WriteLine("\nArchivo creado correctamente en:");
            Console.WriteLine(ruta);
        }
        else
        {
            Console.WriteLine("\nError: no se pudo crear el archivo.");
        }
    }
}
