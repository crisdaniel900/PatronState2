using System;
using System.Threading;

namespace PracticaState
{
    public class SemaforoBEnVerde : Istate
    {
        public void Handle(Context context)
        {
            Console.WriteLine();

            MostrarEstado("Semáforo A", "Rojo", ConsoleColor.Red);
            MostrarEstado("Semáforo B", "Verde", ConsoleColor.Green);

            ContadorRegresivo(Tiempos.Verde);

            MostrarEstado("Semáforo A", "Rojo", ConsoleColor.Red);
            MostrarEstado("Semáforo B", "Amarillo", ConsoleColor.Yellow);

            Logger.Registrar("Semáforo B: Amarillo | Semáforo A: Rojo");

            ContadorRegresivo(Tiempos.Amarillo);

            context.State = new CrucePeatonal();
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
