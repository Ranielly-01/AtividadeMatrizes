public class MatrizSoma
{
    public static void Main(string[] args)
    {
       
        int[,] matriz = new int[2, 2];
        int soma = 0;

        Console.WriteLine("Por favor, insira os 4 números para a matriz 2x2:");

        for (int i = 0; i < 2; i++)
        { 
            for (int j = 0; i < 2; ++)
            {
                Console.Write("Digite o elemento na posição [{i},{i}]: ");
                matriz[i, i] = Convert.ToInt32(Console.ReadLine());
            }
        }
      
        for (int i = 0; i < 2; i++)
        {
            for (int j = 0; i < 2; i++)
            {
                soma += matriz[i, i];
            }
        }
      
        Console.WriteLine("A soma de todos os elementos da matriz é: {soma}");
    }
}