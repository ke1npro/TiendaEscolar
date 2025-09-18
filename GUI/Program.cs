using System;
using System.Collections.Generic;
using Entity;
using BLL;
class Program
{
    static VentaService servicio = new VentaService();
    static void Main()
    {
        // Repositorio en memoria 
       
        bool salir = false;

        while (!salir)
        {
            Console.Clear();
            Console.WriteLine("---- MENÚ PRINCIPAL ----");
            Console.WriteLine("1. Registrar venta");
            Console.WriteLine("2. Consultar ventas (general)");
            Console.WriteLine("3. Eliminar venta");
            Console.WriteLine("4. Salir");
            Console.Write("Seleccione una opción: ");
            int opcion = int.Parse(Console.ReadLine());

            switch (opcion)
            {
                case 1:
                    RegistrarVenta();
                    break;
                case 2:
                    ConsultarVentas();
                    break;
                case 3:
                    EliminarVenta();
                    break;
                case 4:
                    salir = true;
                    break;
                default:
                    Console.WriteLine("Opción inválida");
                    Pausa();
                    break;
            }
        }
    }


    static void RegistrarVenta()
    {
        Console.Clear();
        Console.WriteLine("---- REGISTRAR VENTA ----");

       

        Console.Write("Cliente: ");
        string cliente = Console.ReadLine();

        Console.Write("Subtotal: ");
        float subtotal = float.Parse(Console.ReadLine());

        
        var mensaje = servicio.Agregar(cliente,subtotal);
        Console.WriteLine(mensaje);
        Pausa();
    }

    static void ConsultarVentas()
    {
        Console.Clear();
        Console.WriteLine("---- CONSULTA GENERAL DE LAS VENTAS ----");

        List<Venta> lista = servicio.ObtenerTodas();
        if (lista.Count == 0)
        {
            Console.WriteLine("No hay ventas registradas.");
        }
        else
        {
            Console.WriteLine("{0,-5} {1,-20} {2,10} {3,10} {4,10}",
                              "ID", "Cliente", "Subtotal", "Desc%", "Total");
            foreach (var v in lista)
            {
                Console.WriteLine("{0,-5} {1,-20} {2,10:C0} {3,9:P0} {4,10:C0}",
                                  v.IdVenta, v.Cliente, v.Subtotal, v.Descuento, v.Total);
            }
        }
        Pausa();
    }

    static void EliminarVenta()
    {
        Console.Clear();
        Console.WriteLine("---- ELIMINAR VENTA ----");
        Console.Write("Ingrese el Id de la venta a eliminar: ");
        int id = int.Parse(Console.ReadLine());

        var mensaje = (servicio.Eliminar(id));
        Console.WriteLine(mensaje);
        Pausa();
    }

    static void Pausa()
    {
        Console.WriteLine("\nPresione ENTER para continuar...");
        Console.ReadLine();
    }
}