using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Cálculo_de_venta_con__IGV_y_descuentos
{
    internal class Program
    {
        static double Calcular_IGV(double venta)
        {
            return venta * 0.18;
        }
        static double Obtener_Porcentaje_Descuento(double precio_Venta)
        {
            if (precio_Venta >= 2000)
            {
                return 0.20;
            }
            else if (precio_Venta >= 1500)
            {
                return 0.15;
            }
            else if (precio_Venta >= 1000)
            {
                return 0.10;
            }
            else
            {
                return 0;
            }
        }
        static void Main(string[] args)
        {
            double venta = 0;
            string respuesta;

            do
            {
                Console.Write("Ingrese el valor del producto:");
                double importe = Convert.ToDouble(Console.ReadLine());

                while (importe <= 0)
                {
                    Console.Write("Valor inválido. Ingrese nuevamente:");
                    importe = Convert.ToDouble(Console.ReadLine());
                }

                venta += importe;

                Console.Write("¿Desea ingresar otro producto? (S/N): ");
                respuesta = Console.ReadLine().ToUpper();

                while (respuesta != "S" && respuesta != "N")
                {
                    Console.Write("Ingrese solo S o N: ");
                    respuesta = Console.ReadLine().ToUpper();
                }

            } while (respuesta == "S");

            double igv = Calcular_IGV(venta);
            double precio_Venta = venta + igv;

            double porcentaje = Obtener_Porcentaje_Descuento(precio_Venta);

            double descuento = precio_Venta * porcentaje;
            double precio_Final = precio_Venta - descuento;

            Console.WriteLine("\n========= RESUMEN DE VENTA =========");
            Console.WriteLine($"Valor de venta: S/{venta:F2}");
            Console.WriteLine($"IGV (18%): S/{igv:F2}");
            Console.WriteLine($"Precio de venta: S/{precio_Venta:F2}");
            Console.WriteLine($"Descuento: {porcentaje * 100}%");
            Console.WriteLine($"Monto descuento: S/{descuento:F2}");
            Console.WriteLine($"Precio Final: S/{precio_Final:F2}");
        }
    }
}
