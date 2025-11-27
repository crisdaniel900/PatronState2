using System;
using System.Threading;

namespace PracticaState
{
    public class CrucePeatonal : Istate
    {
        public void Handle(Context context)
        {
            Console.WriteLine();

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"{DateTime.Now:T} | Semáforo A: Rojo\t| Semáforo B: Rojo");
            Console.ResetColor();

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"{DateTime.Now:T} | Cruce peatonal activado. ¡Espere!");
            Console.ResetColor();

            Logger.Registrar("Cruce peatonal activado (Semáforo A: Rojo | Semáforo B: Rojo)");

            ContadorRegresivo(Tiempos.CrucePeatonal);

            context.State = new SemaforoAEnVerde();
        }

        private void ContadorRegresivo(int segundos)
        {
            for (int i = segundos; i > 0; i--)
            {
                Console.Write($"\rTiempo restante (Cruce Peatonal): {i} segundos   ");
                Thread.Sleep(1000);
            }
            Console.WriteLine();
        }
    }
}
