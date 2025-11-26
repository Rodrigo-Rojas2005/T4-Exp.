using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace PRACTICA_4
{
    internal class Program
{
    static int cantidad = 0; 
    static int MAX = 100;    
    static int[] codigos = new int[MAX];      
    static int[] precios = new int[MAX];
    static int[] cantidades = new int[MAX];
    static string[] nombres = new string[MAX];
    static double[] subtotales = new double[MAX]; 
    static void PRODUCTOS()
    {
        Console.Write("¿CUÁNTOS PRODUCTOS REGISTRARÁ?: ");
        int n = int.Parse(Console.ReadLine());
        for (int i = 0; i < n; i++)
        {
            if (cantidad < MAX)
            {
                Console.Write("\nCÓDIGO: ");
                codigos[cantidad] = int.Parse(Console.ReadLine());
                Console.Write("NOMBRE: ");
                nombres[cantidad] = Console.ReadLine();
                Console.Write("PRECIO: ");
                precios[cantidad] = int.Parse(Console.ReadLine());
                Console.Write("CANTIDAD: ");
                cantidades[cantidad] = int.Parse(Console.ReadLine());
                subtotales[cantidad] = precios[cantidad] * cantidades[cantidad];
                cantidad++;
            }
            else
            {
                Console.WriteLine("\nYA NO HAY MÁS ESPACIO EN EL ARREGLO.\n");
                break;
            }
        }
        Console.WriteLine("\nPRODUCTOS REGISTRADOS.\n");
    }
    static void MOSTRAR()
    {
        Console.WriteLine("\n--- LISTA DE PRODUCTOS ---");
        if (cantidad == 0)
            Console.WriteLine("NO HAY PRODUCTOS\n");
        double totalGeneral = 0;
        for (int i = 0; i < cantidad; i++)
        {
            Console.WriteLine("CÓDIGO: " + codigos[i] + " | NOMBRE: " + nombres[i] + " | PRECIO: S/ " + precios[i] + " | CANTIDAD: " + cantidades[i] + " | SUBTOTAL: S/ " + subtotales[i]);
            totalGeneral = totalGeneral + subtotales[i];
        }
        if (cantidad > 0)
            Console.WriteLine("\nTOTAL GENERAL DE LA VENTA: S/ " + totalGeneral + "\n");
    }
    static void BUSCAR()
    {
        Console.Write("\nINGRESE EL CÓDIGO A BUSCAR: ");
        int cod = int.Parse(Console.ReadLine());
        bool encontrado = false;
        for (int i = 0; i < cantidad; i++)
        {
            if (codigos[i] == cod)
            {
                Console.WriteLine("\nPRODUCTO ENCONTRADO:");
                Console.WriteLine("CÓDIGO: " + codigos[i] + " | NOMBRE: " + nombres[i] + " | PRECIO: S/ " + precios[i] + " | SUBTOTAL: S/ " + subtotales[i]);
                encontrado = true;
            }
        }
        if (!encontrado)
            Console.WriteLine("NO EXISTE ESE CÓDIGO\n");
    }
    static void INSERTAR_UNO()
    {
        Console.WriteLine("\n--- INSERTAR UN PRODUCTO ---");
        if (cantidad < MAX)
        {
            Console.Write("CÓDIGO: ");
            codigos[cantidad] = int.Parse(Console.ReadLine());
            Console.Write("NOMBRE: ");
            nombres[cantidad] = Console.ReadLine();
            Console.Write("PRECIO: ");
            precios[cantidad] = int.Parse(Console.ReadLine());
            Console.Write("CANTIDAD: ");
            cantidades[cantidad] = int.Parse(Console.ReadLine());
            subtotales[cantidad] = precios[cantidad] * cantidades[cantidad];
            cantidad++;
            Console.WriteLine("PRODUCTO INSERTADO.\n");
        }
        else
            Console.WriteLine("NO HAY MÁS ESPACIO.\n");
    }
    static void ELIMINAR()
    {
        Console.Write("\nINGRESE EL CÓDIGO A ELIMINAR: ");
        int cod = int.Parse(Console.ReadLine());
        int pos = -1; 
        for (int i = 0; i < cantidad; i++)
        {
            if (codigos[i] == cod)
            {
                pos = i;
                break;
            }
        }
        if (pos == -1)
        {
            Console.WriteLine("NO EXISTE ESE CÓDIGO\n");
        }
        else
        {
            for (int i = pos; i < cantidad - 1; i++)
            {
                codigos[i] = codigos[i + 1];
                precios[i] = precios[i + 1];
                cantidades[i] = cantidades[i + 1];
                nombres[i] = nombres[i + 1];
                subtotales[i] = subtotales[i + 1];
            }
            cantidad--;
            Console.WriteLine("PRODUCTO ELIMINADO.\n");
        }
    }
    static void Main(string[] args)
    {
        int opcion;
        do
        {
            Console.WriteLine("\n*********** MENÚ ***********");
            Console.WriteLine("1) REGISTRAR VARIOS PRODUCTOS (INSERCIÓN MASIVA)");
            Console.WriteLine("2) MOSTRAR PRODUCTOS Y TOTAL GENERAL");
            Console.WriteLine("3) BUSCAR PRODUCTO POR CÓDIGO");
            Console.WriteLine("4) INSERTAR UN SOLO PRODUCTO");
            Console.WriteLine("5) ELIMINAR PRODUCTO");
            Console.WriteLine("6) SALIR");            
            Console.Write("OPCIÓN: ");
            opcion = int.Parse(Console.ReadLine());
            Console.WriteLine();
            switch (opcion)
            {
                case 1:
                    PRODUCTOS(); 
                    break;
                case 2:
                    MOSTRAR();
                    break;
                case 3:
                    BUSCAR();
                    break;
                case 4:
                    INSERTAR_UNO(); 
                    break;
                case 5:
                    ELIMINAR();
                    break;
                case 6:
                    Console.WriteLine("SALIENDO DEL PROGRAMA...");
                    break;
                default:
                    Console.WriteLine("OPCIÓN NO VÁLIDA");
                    break;
            }

        } while (opcion != 7); 
    }
}
}