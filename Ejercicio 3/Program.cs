int opcion;
double radio;
double baset;
double altura;
int num;
double resultado;

double AreaCirculo(double r)
{
    double area = 3.1416 * r * r;
    return area;
}
double AreaTriangulo(double b, double h)
{
    double area = (b * h) / 2;
    return area;
}
int Factorial(int n)
{
    int fact = 1;
    for (int i = 1; i <= n; i++)
    {
        fact = fact * i;
    }
    return fact;
}
string ParImpar(int n)
{
    if (n % 2 == 0)
    {
        return "El numero es par";
    }
    else
    {
        return "El numero es impar";
    }
}
void MostrarResultado(string mensaje)
{
    Console.WriteLine("Resultado:");
    Console.WriteLine(mensaje);
}
do
{
    Console.WriteLine(@"
1. Calcular el area de un circulo
2. Calcular el area de un triangulo
3. Calcular factorial de un numero
4. Determinar si un numero es par o impar
5. Salir
Ingrese una opcion");
opcion = int.Parse(Console.ReadLine());
    switch (opcion)
    {
        case 1:
            Console.WriteLine("Ingrese el radio del circulo");
            radio = double.Parse(Console.ReadLine());
            resultado = AreaCirculo(radio);
            MostrarResultado($"El area del circulo es {resultado} ");
            break;

        case 2:
            Console.WriteLine("Ingrese la base del triangulo");
            baset = double.Parse(Console.ReadLine());
            Console.WriteLine("Ingrese la altura del triangulo");
            altura = double.Parse(Console.ReadLine());
            resultado = AreaTriangulo(baset, altura);
            MostrarResultado($"El area del triangulo es {resultado} ");
            break;

        case 3:
            Console.WriteLine("Ingrese un numero");
            num = int.Parse(Console.ReadLine());
            int fact = Factorial(num);
            MostrarResultado($"El factorial es {fact}");
            break;

        case 4:
            Console.WriteLine("Ingrese un numero");
            num = int.Parse(Console.ReadLine());
            string res = ParImpar(num);
            MostrarResultado(res);
            break;

        case 5:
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
while (5 != opcion);
Console.WriteLine("Programa finalizado");