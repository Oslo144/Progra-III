using ConsoleApp20;

internal class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("*** PRIMER GRAFO DE LA VIDA");

        // Crear vértices
        Vertice v1 = new Vertice(1);
        Vertice v2 = new Vertice(2);
        Vertice v3 = new Vertice(3);
        Vertice v4 = new Vertice(4);
        Vertice v5 = new Vertice(5);

        // Crear aristas
        v1.lstvertice.Add(v2);
        v1.lstvertice.Add(v3);
        v2.lstvertice.Add(v3);
        v2.lstvertice.Add(v4);
        v3.lstvertice.Add(v4);
        v3.lstvertice.Add(v5);
        v4.lstvertice.Add(v5);

        // Mostrar lista de adyacencias
        Console.WriteLine("***** lista de adyaciencias");
        v1.ververtice();
        v2.ververtice();
        v3.ververtice();
        v4.ververtice();
        v5.ververtice();

        Console.WriteLine("\nCaminos posibles:");
        camino(v1, "");

        Console.ReadKey();
    }

    // Función de caminos (versión que genera la salida que tú quieres)
    static void camino(Vertice v, string sp)
    {
        if (v != null)
        {
            Console.WriteLine(sp + v.dato);   // Imprime el número con la indentación

            foreach (var vert in v.lstvertice)
            {
                camino(vert, sp + "\t");     // Tabulación para el siguiente nivel
            }
        }
    }
}