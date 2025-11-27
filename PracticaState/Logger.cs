using System;
using System.IO;

namespace PracticaState
{
    public static class Logger
    {
        private static readonly string ruta = "historial_semaforo.txt";

        public static void Registrar(string mensaje)
        {
            string linea = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} | {mensaje}";
            File.AppendAllText(ruta, linea + Environment.NewLine);
        }
    }
}
