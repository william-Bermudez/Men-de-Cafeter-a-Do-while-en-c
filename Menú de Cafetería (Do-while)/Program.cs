using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Menú_de_Cafetería__Do_while_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int opcion;

            do
            {
                Console.WriteLine("\n--- Menu de Cafeteria ---");
                Console.WriteLine("1) Sumar compra (aplica descuento al superar $50)");
                Console.WriteLine("0) Salir");
                Console.Write("Ingrese una opcion: ");

                opcion = int.Parse(Console.ReadLine());

                if (opcion == 1)
                {
                    double total = 0;

                    do
                    {
                        Console.Write("Ingrese el precio del producto: $");
                        double precio = double.Parse(Console.ReadLine());
                        total = total + precio;
                        Console.WriteLine("Total acumulado: $" + total);

                    } while (total <= 50);

                    double descuento = total * 0.10;
                    double totalFinal = total - descuento;

                    Console.WriteLine("\n--- Ticket de Compra ---");
                    Console.WriteLine("Subtotal: $" + total);
                    Console.WriteLine("Descuento (10%): $" + descuento);
                    Console.WriteLine("Total a pagar: $" + totalFinal);
                }
                else if (opcion != 0)
                {
                    Console.WriteLine("Opcion no valida. Intente de nuevo.");
                }

            } while (opcion != 0);

            Console.WriteLine("\nSaliendo del sistema. Presione cualquier tecla para salir...");
            Console.ReadKey();
        }
    }
}
