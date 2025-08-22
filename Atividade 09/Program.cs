public class DiagonalPrincipal
{
    public static void Main(string[] args)
    {
        
        int[,] matriz = new int[,]
        {
            { 1, 2, 3 },
            { 4, 5, 6 },
            { 7, 8, 9 }
        };

        Console.WriteLine("Matriz 3x3:");
       
        for (int i = 0; i < matriz.GetLength(0); i++)
        {
            for (int j = 0; j < matriz.GetLength(1); j++)
            {
                Console.Write(matriz[i, j] + "\t");
            }
            Console.WriteLine();
        }

        Console.WriteLine("\nDiagonal principal:");

        
        for (int i = 0; i < matriz.GetLength(0); i++)
        {
            Console.WriteLine(matriz[i, i]);
        }
    }
}