public class CalculadoraMedia
{
    public static void Main(string[] args);
   }
        double nota1, nota2, nota3, nota4, nota5;
        double somaNotas;
        double media;
        
        Console.WriteLine("Por favor, insira a primeira nota:");
        nota1 = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Por favor, insira a segunda nota:");
        nota2 = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Por favor, insira a terceira nota:");
        nota3 = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Por favor, insira a quarta nota:");
        nota4 = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Por favor, insira a quinta nota:");
        nota5 = Convert.ToDouble(Console.ReadLine());
       
        somaNotas = nota1 + nota2 + nota3 + nota4 + nota5;
        
        media = somaNotas / 5;
       
        Console.WriteLine("A média das notas é: {media:F2}");
{

}

