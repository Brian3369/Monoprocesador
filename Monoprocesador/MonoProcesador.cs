namespace Monoprocesador
{
    public class MonoProcesador
    {
        private List<Tarea> cola_tareas { get; set; }

        public MonoProcesador()
        {
            cola_tareas = new List<Tarea>();
        }

        public void agregarTarea(Tarea tarea)
        {
            cola_tareas.AddRange(tarea);
        }

        public void ejecutarTareas()
        {
            foreach (var tarea in cola_tareas)
            {
                tarea.ejecutar();
            }
            Console.WriteLine("Todas las tareas han sido ejecutadas.");
        }

    }
}
