namespace Monoprocesador
{
    public class Tarea
    {
        private string nombre { get; set; }
        private int duracion { get; set; }

        public Tarea(string nombre, int duracion)
        {
            this.nombre = nombre;
            this.duracion = duracion;
        }

        public void ejecutar()
        {
            Console.WriteLine($"Ejecutando tarea {nombre} durante {duracion} segundos...");
            Thread.Sleep(duracion * 1000);
            Console.WriteLine($"Tarea {nombre} finalizada.");
        }
    }
}
