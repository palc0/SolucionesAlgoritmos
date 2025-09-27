using System;
using System.Globalization;

namespace EjerciciosArreglos
{
    internal class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== Ejercicios propuestos ===");
                Console.WriteLine("1) Ventas diarias (7 días)");
                Console.WriteLine("2) Temperaturas (10 días)");
                Console.WriteLine("3) Inversión de arreglo (6 números)");
                Console.WriteLine("0) Salir");
                Console.Write("Opción: ");

                switch (Console.ReadLine())
                {
                    case "1": VentasDiarias(); break;
                    case "2": Temperaturas(); break;
                    case "3": InversionArreglo(); break;
                    case "0": return;
                    default: Pausa("Opción inválida."); break;
                }
            }
        }

        // --------------------- 1) Ventas diarias ---------------------
        static void VentasDiarias()
        {
            string[] dias = { "Lunes", "Martes", "Miércoles", "Jueves", "Viernes", "Sábado", "Domingo" };
            decimal[] ventas = new decimal[7];

            for (int i = 0; i < ventas.Length; i++)
                ventas[i] = LeerDecimal($"Monto vendido el {dias[i]}: ", min: 0);

            decimal total = 0m;
            int idxMax = 0;

            for (int i = 0; i < ventas.Length; i++)
            {
                total += ventas[i];
                if (ventas[i] > ventas[idxMax]) idxMax = i;
            }

            decimal promedio = total / ventas.Length;

            Console.WriteLine("\n--- Resultados ---");
            Console.WriteLine($"Total semanal: {total:N2}");
            Console.WriteLine($"Promedio diario: {promedio:N2}");
            Console.WriteLine($"Día con venta máxima: {dias[idxMax]} ({ventas[idxMax]:N2})");
            Pausa();
        }

        // --------------------- 2) Temperaturas ---------------------
        static void Temperaturas()
        {
            double[] temps = new double[10];
            for (int i = 0; i < temps.Length; i++)
                temps[i] = LeerDouble($"Temperatura del día {i + 1}: ");

            double suma = 0, max = temps[0], min = temps[0];
            int sobre30 = 0;

            for (int i = 0; i < temps.Length; i++)
            {
                double t = temps[i];
                suma += t;
                if (t > max) max = t;
                if (t < min) min = t;
                if (t > 30.0) sobre30++;
            }

            double promedio = suma / temps.Length;

            Console.WriteLine("\n--- Resultados ---");
            Console.WriteLine($"Temperatura máxima: {max:F2} °C");
            Console.WriteLine($"Temperatura mínima: {min:F2} °C");
            Console.WriteLine($"Promedio: {promedio:F2} °C");
            Console.WriteLine($"> 30 °C: {sobre30} día(s)");
            Pausa();
        }

        // --------------------- 3) Inversión de arreglo ---------------------
        static void InversionArreglo()
        {
            const int n = 6;
            int[] datos = new int[n];

            for (int i = 0; i < n; i++)
                datos[i] = LeerEntero($"Número #{i + 1}: ");

            // Inversión in-place: O(n) tiempo, O(1) espacio
            for (int i = 0, j = n - 1; i < j; i++, j--)
            {
                int tmp = datos[i];
                datos[i] = datos[j];
                datos[j] = tmp;
            }

            Console.WriteLine("\nArreglo en orden inverso:");
            Console.WriteLine(string.Join(" ", datos));
            Pausa();
        }

        // --------------------- Utilitarios de entrada ---------------------
        static decimal LeerDecimal(string prompt, decimal? min = null)
        {
            while (true)
            {
                Console.Write(prompt);
                string? raw = Console.ReadLine()?.Trim()?.Replace(',', '.');
                if (decimal.TryParse(raw, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal val))
                {
                    if (min.HasValue && val < min.Value)
                    {
                        Console.WriteLine($"El valor debe ser ≥ {min.Value}.");
                        continue;
                    }
                    return val;
                }
                Console.WriteLine("Entrada no válida. Intenta de nuevo.");
            }
        }

        static double LeerDouble(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string? raw = Console.ReadLine()?.Trim()?.Replace(',', '.');
                if (double.TryParse(raw, NumberStyles.Float, CultureInfo.InvariantCulture, out double val))
                    return val;

                Console.WriteLine("Entrada no válida. Intenta de nuevo.");
            }
        }

        static int LeerEntero(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                if (int.TryParse(Console.ReadLine(), out int val))
                    return val;

                Console.WriteLine("Entrada no válida. Intenta de nuevo.");
            }
        }

        static void Pausa(string msg = "\nPresiona una tecla para continuar...")
        {
            Console.WriteLine(msg);
            Console.ReadKey();
        }
    }
}
