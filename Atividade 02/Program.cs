public class SomaVetor
{
    public static void Main(string[] args)
    {
       
        int[] numeros = new int[4];
       
        for (int i = 0; i < 4; i++)
        {
            Console.Write("Por favor, insira o {i + 1} número: ");
            numeros[i] = Convert.ToInt32(Console.ReadLine());
        }
       
        int soma = 0; 
       
        foreach (int numero in numeros)
        {
            soma += numero;
        }

        Console.WriteLine("A soma de todos os números é: {soma}");
    }
}
