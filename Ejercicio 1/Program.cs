int opcion;
string name;
double nota;
double notasuma;
double promedio;
int totalestudiantes = 0;
double sumapromedios = 0;
int aprobados = 0;
int reprobados = 0;

double PromedioNota(double suma)
{
    return suma / 3;
}
void MostrarResultado(string nombre, double promedio)
{
    Console.WriteLine("Resultado del estudiante");
    Console.WriteLine($"Nombre: {nombre}");
    Console.WriteLine($"Promedio: {promedio}");
    if (promedio >= 61)
    {
        Console.WriteLine("Aprobado");
    }
    else
    {
        Console.WriteLine("Reprobado");
    }
}
do
{
    Console.WriteLine(@"
1. Registrar estudiante
2. Mostrar promedio general
3. Mostrar cantidad de aprobados y reprobados
4. Salir");
    Console.WriteLine("Ingrese una opcion");
    opcion = int.Parse(Console.ReadLine());
    switch (opcion)
    {
        case 1:
            Console.WriteLine("Registrar estudiante");
            Console.WriteLine("Ingrese su nombre");
            name = Console.ReadLine();
            notasuma = 0;
            for (int i = 1; i <= 3; i++)
            {
                Console.WriteLine($"Ingrese la nota {i}");
                nota = double.Parse(Console.ReadLine());
                notasuma = notasuma + nota;
            }
            promedio = PromedioNota(notasuma);
            Console.WriteLine($"El promedio del estudiante es {promedio}");
            if (promedio >= 61)
            {
                Console.WriteLine("Esta aprobado");
                aprobados++;
            }
            else
            {
                Console.WriteLine("Esta reprobado");
                reprobados++;
            }
            sumapromedios = sumapromedios + promedio;
            totalestudiantes++;
            MostrarResultado(name, promedio);
            break;

        case 2:
            if (totalestudiantes > 0)
            {
                double promediogeneral = sumapromedios / totalestudiantes;
                Console.WriteLine($"Promedio general: {promediogeneral}");
            }
            else
            {
                Console.WriteLine("No hay estudiantes registrados");
            }
            break;

        case 3:
            Console.WriteLine($"Cantidad de aprobados: {aprobados}");
            Console.WriteLine($"Cantidad de reprobados: {reprobados}");
            break;

        case 4:
            Console.WriteLine("Saliendo...");
            break;

        default:
            Console.WriteLine("Opcion no valida");
            break;
    }

    Console.WriteLine("Presione una tecla para continuar...");
    Console.ReadLine();
    Console.Clear();

}
while (opcion != 4);
Console.WriteLine("Saliendo..............");