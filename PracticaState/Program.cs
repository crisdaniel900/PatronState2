using System;

namespace PracticaState
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("CONFIGURAR TIEMPOS DEL SEMÁFORO");

            Console.Write("¿Cuántos segundos durará la luz VERDE? ");
            Tiempos.Verde = int.Parse(Console.ReadLine());

            Console.Write("¿Cuántos segundos durará la luz AMARILLA? ");
            Tiempos.Amarillo = int.Parse(Console.ReadLine());

            Console.Write("¿Cuántos segundos durará el CRUCE PEATONAL? ");
            Tiempos.CrucePeatonal = int.Parse(Console.ReadLine());

            Console.WriteLine("\nIniciando semáforo...\n");

            Context contexto = new Context(new SemaforoAEnVerde());
            while (true)
            {
                contexto.Request();
            }
        }
    }
}
