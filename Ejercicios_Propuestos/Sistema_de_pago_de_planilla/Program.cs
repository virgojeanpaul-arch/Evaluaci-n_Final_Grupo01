using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sistema_de_pago_de_planilla
{
    internal class Program
    {
        static decimal calcular_Descuento(decimal sueldo)
        {
            return sueldo * 0.13m;
        }
        static void agregar_Sueldos(decimal[] sueldos, ref int cantidad)
        {
            if (cantidad == sueldos.Length)
            {
                Console.WriteLine("Ya no se pueden registrar más trabajadores.");
                return;
            }

            decimal sueldo;

            do
            {
                Console.Write("Ingrese sueldo bruto: ");
                sueldo = Convert.ToDecimal(Console.ReadLine());

                if (sueldo <= 0)
                {
                    Console.WriteLine("El sueldo debe ser mayor que cero.");
                }
            } while (sueldo <= 0);

            sueldos[cantidad] = sueldo;
            cantidad++;

            Console.WriteLine("Trabajador registrado correctamente");
        }
        static void mostrar_Sueldos(decimal[] sueldos, int cantidad)
        {
            if (cantidad == 0)
            {
                Console.WriteLine("No existen registros.");
                return;
            }

            Console.WriteLine("\nSUELDOS REGISTRADOS");

            for (int i = 0; i < cantidad; i++)
            {
                Console.WriteLine($"Trabajador {i + 1}: S/ {sueldos[i]}");
            }
        }
        static void reporte_Final(decimal[] sueldos, int cantidad)
        {
            if (cantidad == 0)
            {
                Console.WriteLine("No existen registros.");
                return;
            }

            decimal total_Bruto = 0;
            decimal total_Descuento = 0;
            decimal total_Neto = 0;

            Console.WriteLine("\nREPORTE DE PLANILLA");

            for (int i = 0; i < cantidad; i++)
            {
                decimal descuento = calcular_Descuento(sueldos[i]);
                decimal neto = sueldos[i] - descuento;

                Console.WriteLine("-------------------------------------");
                Console.WriteLine($"Trabajador {i + 1}");
                Console.WriteLine($"Sueldo bruto  : S/{sueldos[i]:F2}");
                Console.WriteLine($"Descuento      : S/{descuento:F2}");
                Console.WriteLine($"Sueldo Neto   : S/{neto:F2}");

                total_Bruto += sueldos[i];
                total_Descuento += descuento;
                total_Neto += neto;
            }

            Console.WriteLine($"\nTOTAL BRUTO: S/{total_Bruto}");
            Console.WriteLine($"TOTAL DESCUENTOS: S/{total_Descuento}");
            Console.WriteLine($"TOTAL NETO: S/{total_Neto:F2}");
        }
        static void Main(string[] args)
        {
            int trabajadores;

            do
            {
                Console.Write("Cantidad de trabajadores: ");
                trabajadores = Convert.ToInt32(Console.ReadLine());

                if (trabajadores <= 0)
                {
                    Console.WriteLine("Debe ingresar una cantidad mayor que cero.");
                }
            } while (trabajadores <= 0);

            decimal[] sueldos = new decimal[trabajadores];
            int cantidad = 0;

            int opcion;

            do
            {
                Console.WriteLine("\n========= MENU =========");
                Console.WriteLine("1. Agregar sueldos.");
                Console.WriteLine("2. Mostrar sueldos.");
                Console.WriteLine("3. Reporte de planilla.");
                Console.WriteLine("4. Salir");
                Console.Write("Seleccione una las opciones (1-4): ");
                opcion = Convert.ToInt32(Console.ReadLine());

                switch (opcion)
                {
                    case 1:
                        agregar_Sueldos(sueldos, ref cantidad);
                        break;

                    case 2:
                        mostrar_Sueldos(sueldos, cantidad);
                        break;

                    case 3:
                        reporte_Final(sueldos, cantidad);
                        break;

                    case 4:
                        Console.WriteLine("Fin del programa.");
                        break;

                    default:
                        Console.WriteLine("Opción incorrecta.");
                        break;
                }
            } while (opcion != 4);
        }
    }
}
