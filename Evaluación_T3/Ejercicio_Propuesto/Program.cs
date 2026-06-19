using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio_Propuesto
{
    internal class Program
    {
        const double nota_Minima = 11;
        static void Main(string[] args)
        {
            string continuar;

            do
            {
                string[] evaluaciones = { "T1", "T2", "T3", "Evaluación Final" };
                double[] pesos = { 0.10, 0.20, 0.30, 0.40 };
                double[] notas = new double[4];

                Console.WriteLine("=================================");
                Console.WriteLine("      SISTEMA DE EVALUACIÓN");
                Console.WriteLine("=================================");

                string nombre;

                do
                {
                    Console.Write("Ingrese el nombre del estudiante: ");
                    nombre = Console.ReadLine();

                    if (string.IsNullOrWhiteSpace(nombre))
                    {
                        Console.WriteLine("Error: Debe ingresar un nombre.");
                    }
                } while (string.IsNullOrWhiteSpace(nombre));

                Console.WriteLine("\nIngrese las notas del alumno.");
                Console.WriteLine("Las notas deben estar entre 0 y 20.");
                Console.WriteLine();

                for (int i = 0; i < evaluaciones.Length; i++)
                {
                    notas[i] = Leer_Nota(evaluaciones[i]);
                }

                double promedio = Calcular_Promedio(notas, pesos);
                string condicion = Determinar_Condicion(promedio);
                Mostrar_Reporte(nombre, evaluaciones, 
                    notas, pesos, promedio, condicion);

                Console.Write("\n¿Desea evaluar otro estudiante? (S/N): ");
                continuar = Console.ReadLine().ToUpper();
            } while (continuar == "S");

            Console.WriteLine("\nPrograma finalizado.");
        }
        static double Leer_Nota(string evaluacion)
        {
            double nota;

            do
            {
                Console.Write($"{evaluacion}: ");

                if (double.TryParse(Console.ReadLine(), out nota))
                {
                    if (nota >= 0 && nota <= 20)
                    {
                        return nota;
                    }
                }

                Console.WriteLine("Error: Ingrese una nota válida entre 0 y 20.");
            } while (true);
        }
        static double Calcular_Promedio(double[] notas, double[] pesos)
        {
            double promedio = 0;

            for (int i = 0; i < notas.Length; i++)
            {
                promedio += notas[i] * pesos[i];
            }

            return promedio;
        }
        static string Determinar_Condicion(double promedio)
        {
            if (promedio >= nota_Minima)
            {
                return "APROBADO";
            }
            else
            {
                return "DESAPROBADO";
            }
        }
        static void Mostrar_Reporte(string nombre, string[] evaluaciones,
            double[] notas, double[] pesos, double promedio, string condicion)
        {
            Console.WriteLine("\n==================================");
            Console.WriteLine("    RESULTADO DE LA EVALUACIÓN");
            Console.WriteLine("==================================");
            Console.WriteLine($"\nAlumno: {nombre}\n");
            Console.WriteLine("Evaluación              Nota    Peso    Aporte");
            Console.WriteLine("------------------------------------------------");

            for (int i = 0; i < evaluaciones.Length; i++)
            {
                double aporte = notas[i] * pesos[i];

                Console.WriteLine(
                    $"{evaluaciones[i],-20}{notas[i],8:F2}{(pesos[i] * 100),8:F0}%{aporte,10:F2}");
            }

            Console.WriteLine("------------------------------------------------");

            Console.WriteLine($"Promedio Final : {promedio:F2}");
            Console.WriteLine($"Condición      : {condicion}");

            if (condicion == "APROBADO")
            {
                Console.WriteLine("Resultado      : El alumno aprobó el curso.");
            }
            else
            {
                Console.WriteLine("Resultado      : El alumno desaprobó el curso.");
            }
        }
    }
}
