using System.Security;
using Microsoft.VisualBasic;

namespace _36_AscensoristaSotaSospita;

class Program
{
    public class Robat
    {
        public int planta { get; set; }
        public bool trobat { get; set; } = false;
    }

    static void Main(string[] args)
    {
        var linies = File.ReadAllText("ex1.txt"); // cas 1
        // var linies = File.ReadAllText("ex2.txt"); // cas 2
        // var linies = File.ReadAllText("ex3.txt"); // cas 3

        int planta = 0;
        List<int> parat = [];

        List<Robat> robats = [new() { planta = 1, trobat = false }, new() { planta = 29, trobat = false }]; // cas 1
        // List<Robat> robats = [new() { planta = 15, trobat = false }]; // cas 2
        // List<Robat> robats = [new() { planta = 72, trobat = false }]; // cas 3

        // Me recorre la lista y me mira donde para
        for (int i = 0; i < linies.Length; i++)
        {
            if (linies[i] == 'U')
            {
                planta++;
            }
            if (linies[i] == 'D')
            {
                planta--;
            }
            if (linies[i] == '*')
            {
                parat.Add(planta);
                Console.Write(planta + " ");
            }
        }

        Console.WriteLine();

        // Marca qué plantas robadas han coincidido con alguna parada
        for (int i = 0; i < parat.Count; i++)
        {
            for (int j = 0; j < robats.Count; j++)
            {
                if (parat[i] == robats[j].planta)
                {
                    robats[j].trobat = true;
                }
            }
        }

        // Comprueba si se han encontrado todas las plantas de 'robats'
        bool totsTrobats = robats.Count > 0;
        for (int j = 0; j < robats.Count; j++)
        {
            if (!robats[j].trobat)
            {
                totsTrobats = false;
                break;
            }
        }

        // Respuesta
        if (totsTrobats)
        {
            Console.WriteLine("Solució: SI");
        }
        else
        {
            Console.WriteLine("Solució: NO");
        }
    }
}