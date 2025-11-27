using System;
using System.Threading;

namespace PracticaState
{
    public class SemaforoAEnVerde : Istate
    {
        public void Handle(Context context)
        {
            Console.WriteLine();

            MostrarEstado("Semáforo A", "Verde", ConsoleColor.Green);
            MostrarEstado("Semáforo B", "Rojo", ConsoleColor.Red);

            ContadorRegresivo(Tiempos.Verde);

            MostrarEstado("Semáforo A", "Amarillo", ConsoleColor.Yellow);
            MostrarEstado("Semáforo B", "Rojo", ConsoleColor.Red);

            Logger.Registrar("Semáforo A: Amarillo | Semáforo B: Rojo");

            ContadorRegresivo(Tiempos.Amarillo);

            context.State = new SemaforoBEnVerde();
        }

        private void MostrarEstado(string nombre, string color, ConsoleColor consolaColor)
        {
            Console.ForegroundColor = consolaColor;
            Console.WriteLine($" {DateTime.Now:T} | {nombre}:{color}");
            Console.ResetColor();
        }

        private void ContadorRegresivo(int segundos)
        {
            for (int i = segundos; i > 0; i--)
            {
                Console.Write($"\rTiempo restante: {i} segundos   ");
                Thread.Sleep(1000);
            }
            Console.WriteLine();
        }
    }
}
