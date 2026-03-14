int opcion;
string namepro;
double canventa;
double preciounita;
double totalventa;
double totalvendido = 0;
double ventamayor = 0;
int cantidadventas = 0;

double TotalVenta(double cantidad, double precio)
{
    double total = cantidad * precio;
    return total;
}
void MostrarVenta(string producto, double cantidad, double precio, double total)
{
    Console.WriteLine("Resumen de la venta");
    Console.WriteLine($"Producto: {producto}");
    Console.WriteLine($"Cantidad: {cantidad}");
    Console.WriteLine($"Precio unitario: {precio}");
    Console.WriteLine($"Total venta: {total}");
}

do
{
    Console.WriteLine(@"
1. Registrar venta
2. Mostrar total vendido
3. Mostrar promedio de ventas
4. Mostrar venta mayor registrada
5. Salir
Ingrese una opcion");

    opcion = int.Parse(Console.ReadLine());
    switch (opcion)
    {
        case 1:
            Console.WriteLine("Ingrese el nombre del producto");
            namepro = Console.ReadLine();
            Console.WriteLine("Ingrese la cantidad de venta");
            canventa = double.Parse(Console.ReadLine());
            Console.WriteLine("Ingrese el precio unitario");
            preciounita = double.Parse(Console.ReadLine());
            totalventa = TotalVenta(canventa, preciounita);
            MostrarVenta(namepro, canventa, preciounita, totalventa);
            totalvendido += totalventa;
            cantidadventas++;
            if (totalventa > ventamayor)
            {
                ventamayor = totalventa;
            }
            break;

        case 2:
            Console.WriteLine($"Total vendido: {totalvendido}");
            break;

        case 3:
            if (cantidadventas > 0)
            {
                double promedio = totalvendido / cantidadventas;
                Console.WriteLine($"Promedio de ventas: {promedio}");
            }
            else
            {
                Console.WriteLine("No hay ventas registradas");
            }
            break;

        case 4:
            Console.WriteLine($"Venta mayor registrada: {ventamayor}");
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