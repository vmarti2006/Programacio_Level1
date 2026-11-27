namespace _37_ElXifratgeDelCesar;

class Program
{
    static void Main(string[] args)
    {
        var lletra_sinforma = File.ReadAllText("TextACodificar.txt");
        var lletra = lletra_sinforma.ToLower();

        List<char> abc = ['a', 'b', 'c', 'ç', 'd', 'e', 'f', 'g', 'h', 'i', 'j', 'k', 'l', 'm', 'n', 'ñ', 'o', 'p', 'q', 'r', 's', 't', 'u', 'v', 'w', 'x', 'y', 'z'];

        string codificat = "";
        
        for (int ubicacio = 0; ubicacio < lletra.Length; ubicacio++){
            for (int letra = 0; letra < abc.Count; letra++){
                if (lletra[ubicacio] == ' '){ codificat+=' '; break;}
                if (lletra[ubicacio] == abc[letra]){
                    int num = letra+4;
                    if (num > abc.Count){ num-=abc.Count;}
                    codificat+= abc[num];
                }
            }
        }
        Console.WriteLine(codificat);
    }
}
