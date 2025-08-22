public class MatrixAddition
{
    public static void Main(string[] args)
    {
        
        int[,] matriz1 = { { 1, 2 }, { 3, 4 } };
        int[,] matriz2 = { { 5, 6 }, { 7, 8 } };
        int[,] matrizSoma = new int[2, 2];

        Console.WriteLine("Matriz 1:");
        ImprimirMatriz(matriz1);

        Console.WriteLine("\nMatriz 2:");
        ImprimirMatriz(matriz2);
       
        for (int i = 0; i < 2; i++)
        {
            for (int j = 0; j < 2; j++)
            {
                matrizSoma[i, j] = matriz1[i, j] + matriz2[i, j];
            }
        }
        Console.WriteLine("\nMatriz Soma:");
        ImprimirMatriz(matrizSoma);
    }

    public static void ImprimirMatriz(int[,] matriz)
    {
        for (int i = 0; i < matriz.GetLength(0); i++)
        {
            for (int j = 0; j < matriz.GetLength(1); j++)
            {
                Console.Write(matriz[i, j] + " ");
            }
            Console.WriteLine();
        }
    }
}