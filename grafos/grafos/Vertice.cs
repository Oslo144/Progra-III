using System;
using System.Collections.Generic;

namespace ConsoleApp20
{
    internal class Vertice
    {
        public int dato { get; set; }
        public List<Vertice> lstvertice { get; set; }

        public Vertice(int d)
        {
            dato = d;
            lstvertice = new List<Vertice>();
        }

        // Método para mostrar la lista de adyacencias exactamente como lo pediste
        public void ververtice()
        {
            Console.Write(dato + " -> [");
            foreach (var v in lstvertice)
            {
                Console.Write(v.dato + "-");
            }
            Console.WriteLine("]");
        }
    }
}