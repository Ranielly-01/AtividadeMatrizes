public class Program
{
    public static void Main(string[] args)
    {
       
        int[] meuVetor = new int[3];

        Console.WriteLine("Por favor, insira 3 valores inteiros:");

        for (int i = 0; i < meuVetor.Length; i++)
        {
            Console.Write("Digite o valor para a posição {i}: ");
            
        }

        Console.WriteLine("\n Valores lidos do vetor:");

        
        for (int i = 0; i < meuVetor.Length; i++)
        {
            
            Console.WriteLine("Vetor[{i}]: {meuVetor[i]}");
        }
    }
}