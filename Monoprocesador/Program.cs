using Monoprocesador;

var monoProcesador = new MonoProcesador();

while (true)
{
    Console.WriteLine("Seleccione una opcion");
    Console.WriteLine("1 - Agregar tarea");
    Console.WriteLine("2 - Ejecuatr todas las tareas");
    Console.WriteLine("3 - Finalizar programa");

    var opcion = int.Parse(Console.ReadLine());

    switch (opcion)
    {
        case 1 :
            Console.WriteLine("Diga el nombre de la tarea");
            var nombre = Console.ReadLine();
            Console.WriteLine("Diga la duracion de la tarea");
            var duracion = int.Parse(Console.ReadLine());

            monoProcesador.agregarTarea(new Tarea(nombre, duracion));
            Console.WriteLine($"Se agrego la tarea {nombre} con una duracion de {duracion}");
            Console.WriteLine("Preciona Enter para finalizar");
            Console.ReadLine();
            Console.Clear();
            break;
        case 2 :
            monoProcesador.ejecutarTareas();
            Console.WriteLine("Preciona Enter para finalizar");
            Console.ReadLine();
            Console.Clear();
            break;
        case 3:
            Environment.Exit(0);
            break;
        default:
            Console.WriteLine("Opcion no valida");
            break;
    }
}