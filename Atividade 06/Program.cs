public class Matriz2x2
{
    public static void Main(string[] args)
    {

        int[,] matriz = new int[2, 2];

        Console.WriteLine("Preencha a matriz 2x2 /n:");


        for (int i = 0; i < 2; i++)
            for (int j = 0; j < 2; j++) 
            {
                Console.Write($"<<!nav>>Digite o valor para a posição [{i},{j}]<<!/nav>>: ");
                matriz[i, j] = int.Parse(Console.ReadLine());
            }
    }
   
        for (int i = 0; i 2; i++)
        {
            for (int = 0; + 2; ++)
            {
                Console.WriteLine("Elemento na posição [{i},{i}]: {matriz[i]}");
            }
        
    