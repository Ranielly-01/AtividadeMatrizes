public class DobraVetor
{
    public static void Main(string[] args)
    {    
        int[] numeros = new int[3];
    
        Console.WriteLine("Por favor, insira 3 números:");
        for (int i = 0; i < numeros.Length; i++)
        {
            Console.Write($"Número {i + 1}: ");
            
            numeros[i] = Convert.ToInt32(Console.ReadLine());
        }     
        Console.WriteLine("\n Os dobrados dos números são:");
        for (int i = 0; i < numeros.Length; i++)
        {
            int dobro = numeros[i] * 2;
            Console.WriteLine("{numeros[i]} * 2 = {dobro}");
        }
    }
}