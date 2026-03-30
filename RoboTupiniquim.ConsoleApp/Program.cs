using System.Runtime.InteropServices;

namespace RoboTupiniquim.ConsoleApp;

class Program
{
    static void Main(string[] args)
    {
        while (true)
        {
            ExibirTitulo();

            Robo.Configurar(1, 2, 'N');
            Robo.ExecutarComando("EMEMEMEMM");

            if (!JogadorDesejaContinuar())
                break;
        }
    }

    static void ExibirTitulo()
    {
        Console.Clear();
        Console.WriteLine("---------------------------------");
        Console.WriteLine("Robô Tupiniquim");
        Console.WriteLine("---------------------------------");
    }

    static bool JogadorDesejaContinuar()
    {
        Console.WriteLine("---------------------------------");
        Console.Write("Deseja continuar? (s/N): ");

        if (Console.ReadLine()?.ToUpper() != "S")
            return false;

        return true;
    }
}
