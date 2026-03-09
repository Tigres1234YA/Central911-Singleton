using System;

public class Central_911
{
    // 1. Atributo estático de la instancia única
    private static Central_911 _instance;
    private static readonly object _lock = new object();

    public string Central { get; private set; }

    // 2. Constructor privado
    private Central_911()
    {
        Central = "Central 911";
    }

    // Método para obtener la única instancia
    public static Central_911 Obtener_Instancia()
    {
        if (_instance == null)
        {
            lock (_lock)
            {
                if (_instance == null)
                {
                    _instance = new Central_911();
                }
            }
        }

        return _instance;
    }

    // Método para conectar llamadas
    public void ConectarLlamada(Operador operador, string tipoEmergencia)
    {
        Console.WriteLine("\nLlamada conectada con el operador " + operador.Nombre);
        operador.AtiendeEmergencia(tipoEmergencia);
    }
}

public class Operador
{
    public int Id_Operador { get; set; }
    public string Nombre { get; set; }

    public Operador(int id, string nombre)
    {
        Id_Operador = id;
        Nombre = nombre;
    }

    public void AtiendeEmergencia(string tipoEmergencia)
    {
        Console.WriteLine($"Operador {Nombre} atendiendo emergencia de tipo: {tipoEmergencia}");

        switch (tipoEmergencia)
        {
            case "Intento de suicidio":
                Console.WriteLine("Enviando unidades de apoyo y rescate");
                break;

            case "Incendio":
                Console.WriteLine("Enviando bomberos");
                break;

            case "Accidente":
                Console.WriteLine("Enviando paramédicos y oficiales");
                break;

            case "Violencia":
                Console.WriteLine("Enviando patrulla policial");
                break;

            case "Robo":
                Console.WriteLine("Enviando policía inmediatamente");
                break;

            case "Emergencia médica":
                Console.WriteLine("Enviando ambulancia");
                break;

            default:
                Console.WriteLine("Tipo de emergencia no reconocido");
                break;
        }
    }
}

class Program
{
    static void Main(string[] args)
    {
        // Obtener la instancia única
        Central_911 Llamada1 = Central_911.Obtener_Instancia();
        Central_911 Llamada2 = Central_911.Obtener_Instancia();

        // Crear más operadores
        Operador op1 = new Operador(1, "Laura");
        Operador op2 = new Operador(2, "Carlos");
        Operador op3 = new Operador(3, "Ana");
        Operador op4 = new Operador(4, "Miguel");
        Operador op5 = new Operador(5, "Sofia");

        // Más llamadas de emergencia
        Llamada1.ConectarLlamada(op1, "Incendio");
        Llamada1.ConectarLlamada(op2, "Accidente");
        Llamada1.ConectarLlamada(op3, "Robo");
        Llamada1.ConectarLlamada(op4, "Violencia");
        Llamada1.ConectarLlamada(op5, "Emergencia médica");

        Llamada2.ConectarLlamada(op2, "Intento de suicidio");
        Llamada2.ConectarLlamada(op3, "Incendio");
        Llamada2.ConectarLlamada(op1, "Accidente");

        // Verificar que es la misma instancia
        Console.WriteLine();
        Console.WriteLine("ReferenceEquals: " + ReferenceEquals(Llamada1, Llamada2));

        Console.ReadKey();
    }
}