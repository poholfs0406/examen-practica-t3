namespace Examen_Exposicion_T3
{
    internal class Program
    {
        class Producto
        {
            public string nombre;
            public int cantidad;
            public double precio;

            public double Subtotal()
            {
                return cantidad * precio;
            }
        }
            static void Main(string[] args)
            {
                Producto[] productos = new Producto[5];
                int contador = 0;
                int opcion;

                do
                {
                    Console.WriteLine("\n--- SISTEMA DE VENTAS ---");
                    Console.WriteLine("1. Registrar producto");
                    Console.WriteLine("2. Listar productos");
                    Console.WriteLine("3. Buscar producto por nombre");
                    Console.WriteLine("4. Modificar precio");
                    Console.WriteLine("5. Salir");
                    Console.Write("Elija una opción: ");
                    opcion = int.Parse(Console.ReadLine());

                    if (opcion == 1)
                    {
                        if (contador < 5)
                        {
                            Producto p = new Producto();

                            Console.Write("Ingrese nombre del producto: ");
                            p.nombre = Console.ReadLine();

                            Console.Write("Ingrese cantidad vendida: ");
                            p.cantidad = int.Parse(Console.ReadLine());

                            Console.Write("Ingrese precio unitario: ");
                            p.precio = double.Parse(Console.ReadLine());

                            productos[contador] = p;
                            contador++;

                            Console.WriteLine("Producto registrado correctamente.");
                        }
                        else
                        {
                            Console.WriteLine("Ya se registraron los 5 productos permitidos.");
                        }
                    }
                    else if (opcion == 2)
                    {
                        double total = 0;
                        Console.WriteLine("\n--- LISTA DE PRODUCTOS ---");
                        for (int i = 0; i < contador; i++)
                        {
                            Console.WriteLine($"Nombre: {productos[i].nombre} | Cantidad: {productos[i].cantidad} | Precio: {productos[i].precio} | Subtotal: {productos[i].Subtotal()}");
                            total += productos[i].Subtotal();
                        }
                        Console.WriteLine($"Total general: {total}");
                    }
                    else if (opcion == 3)
                    {
                        Console.Write("Ingrese el nombre del producto a buscar: ");
                        string buscar = Console.ReadLine();
                        bool encontrado = false;

                        for (int i = 0; i < contador; i++)
                        {
                            if (productos[i].nombre.ToLower() == buscar.ToLower())
                            {
                                Console.WriteLine($"Nombre: {productos[i].nombre} | Cantidad: {productos[i].cantidad} | Precio: {productos[i].precio} | Subtotal: {productos[i].Subtotal()}");
                                encontrado = true;
                                break;
                            }
                        }

                        if (!encontrado)
                        {
                            Console.WriteLine("Producto no encontrado.");
                        }
                    }
                    else if (opcion == 4)
                    {
                        Console.Write("Ingrese el nombre del producto para modificar el precio: ");
                        string nombreMod = Console.ReadLine();
                        bool modificado = false;

                        for (int i = 0; i < contador; i++)
                        {
                            if (productos[i].nombre.ToLower() == nombreMod.ToLower())
                            {
                                Console.Write("Ingrese el nuevo precio: ");
                                productos[i].precio = double.Parse(Console.ReadLine());
                                Console.WriteLine("Precio actualizado correctamente.");
                                modificado = true;
                                break;
                            }
                        }

                        if (!modificado)
                        {
                            Console.WriteLine("Producto no encontrado.");
                        }
                    }
                    else if (opcion == 5)
                    {
                        Console.WriteLine("Saliendo del sistema...");
                    }
                    else
                    {
                        Console.WriteLine("Opción no válida.");
                    }

                } while (opcion != 5);
            }
    }
}


    
