using System.Numerics;

namespace Examen_Trimestral1;

class Program
{
    const int Apagat = 0;
    const int Ences = 1;
    const int Explotat = 2;

    static void Main(string[] args)
    {
        int[] barrils = [4, 2, 3, 5, 2];
        int [] estatBarrils = [Apagat,Apagat,Apagat,Apagat,Apagat];
        var inicial = 1;

        estatBarrils[inicial]= Ences;
        int torn=0;
        Console.WriteLine($"Torn: {torn}");

        while (NoEstanTotsExplotats(estatBarrils))
        {
            torn++;
            // Rebaixar metxes
            for (int i= 0; i<barrils.Length; i++)
            {
                if (estatBarrils[i]==Ences){barrils[i]--;}
                Console.WriteLine($"Torn: {torn}");
            }
            
            // Comprobar explosions
            for (int i= 0; i<barrils.Length; i++){
                if (estatBarrils[i]==Ences && barrils[i]==0){
                    Console.WriteLine($"El barril {i} a explotat");
                    estatBarrils[i]=Explotat;
                    estatBarrils = EncenElsBarrils(i,estatBarrils);
                }
            }
        }
    }

    public static int[] EncenElsBarrils(int posicio, int[] estatBarrils)
    {
        for (int i= posicio-2; i > posicio+2;i++)
        {
            if (i>=0 &&i<estatBarrils.Length){
                if (estatBarrils[i]==Apagat){
                    estatBarrils=Ences;
                }    
            }
        }
        return estatBarrils;
    }

    public static bool NoEstanTotsExplotats(int[] estatBarrils)
    {
        foreach(var barril in estatBarrils){
            if (barril!=Explotat){return true;}
        }
        return false;
    }
}
