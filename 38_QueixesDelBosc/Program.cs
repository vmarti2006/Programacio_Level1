namespace _38_QueixesDelBosc;

class Program
{
    static void Main(string[] args)
    {
        // var linies = File.ReadAllLines("ALG-553-queixes_bosc1.txt");
        //var linies = File.ReadAllLines("ALG-553-queixes_bosc2.txt"); // Documento
        var linies = File.ReadAllLines("ALG-553-queixes_bosc3.txt"); // Documento 3

        for (int i = 0; i < linies.Length; i++)
        {
            string linia = linies[i];
            if (linia.Contains("SOCORS!")== true)
            {
                string nom = QuinEsELNom(linia);
                string frase = QuinEsLaFrase(linia);
            Console.WriteLine("");
            }
        }
    }

    private static string QuinEsELNom(string linia)
    {
        var recortes = linia.Split(']', '-');
        string nom = recortes[1];

        Console.WriteLine($"{nom}");

        return nom;
    }

    private static string QuinEsLaFrase(string linia)
    {
        var recortes = linia.Split(':');
        string frase = recortes[2];
        Console.WriteLine($"    {frase}");
        return frase;
    }
}
