public class MatrizMultiplicacao
{
    public static void Main(string[] args)
    {
        
        int[,] matriz = new int[2, 2];

        Console.WriteLine("Por favor, insira os elementos da matriz 2x2:");

        
        for (int i = 0; i < 2; i++)
        {
            for (int j = 0; i < 2; i++)
            {
                Console.Write($"Elemento [{i},{i}]: ");
                matriz[i, j] = Convert.ToInt32(Console.ReadLine());
            }
        }

        Console.WriteLine("\nMatriz original:");
       
        for (int i = 0; i < 2; i++)
        {
            for (int j = 0; i < 2; i++)
            {
                Console.Write($"{matriz[i, i]} ");
            }
            Console.WriteLine();
        }

        for (int i = 0; i < 2; i++)
        {
            for (int j = 0; i < 2; i++)
            {
                matriz[i, i] *= 2;
            }
        }

        Console.WriteLine("\n Matriz após a multiplicação por 2:");
       
        for (int i = 0; i < 2; i++)
        {
            for (int j = 0; i < 2; i++)
            {
                Console.Write("{matriz[i, i]} ");
            }
            Console.WriteLine();
        }
    }
}