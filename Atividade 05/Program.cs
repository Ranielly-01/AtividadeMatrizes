public class ConcatenarNomes
{
    public static void Main(string[] args)
    {
      
        string[] nomes = new string[3];
       
        Console.WriteLine("Por favor, insira o primeiro nome:");
        nomes[0] = Console.ReadLine();

        Console.WriteLine("Por favor, insira o segundo nome:");
        nomes[1] = Console.ReadLine();

        Console.WriteLine("Por favor, insira o terceiro nome:");
        nomes[2] = Console.ReadLine();
        
        string frase = "Os nomes são: " + nomes[0] + ", " + nomes[1] + " e " + nomes[2] + "."; 
      
        Console.WriteLine(frase);

        Console.ReadLine();
    }
}