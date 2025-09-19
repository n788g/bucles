using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Channels;
using System.Runtime.Remoting.Metadata.W3cXsd2001;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Schema;

namespace BLUCLES
{
    internal class Program
    {
        static void Main(string[] args)
        {
                for (int i = 3; i > 0; i--)
                 {
                Console.Clear();
                Console.WriteLine("**" + i + "**");
                Console.Beep(900, 600);  // Emite un beep de 900 Hz durante 600 ms
                Thread.Sleep(700);  // Pausa de 700 ms
                 }
        
                // Solicitar el número de estudiantes a evaluar
                Console.WriteLine("Ingrese el numero de estudiantes a evaluar: ");
                int numero = int.Parse(Console.ReadLine());

                // Inicializar contadores
                int aprobados = 0;
                int desaprobados = 0;

                // Iterar sobre cada estudiante
                for (int i = 0; i < numero; i++)
                {
                    Console.WriteLine($"Ingrese la nota del estudiante {i + 1}: ");
                    float nota = float.Parse(Console.ReadLine());

                    // Verificar si el estudiante aprobó o desaprobó
                    if (nota >= 11.5)
                    {
                        aprobados++; // Incrementar contador de aprobados
                    }
                    else
                    {
                        desaprobados++; // Incrementar contador de desaprobados
                    }
                }

                // Mostrar resultados finales
                Console.WriteLine($"Estudiantes aprobados: {aprobados}");
                Console.WriteLine($"Estudiantes desaprobados: {desaprobados}");

                Console.WriteLine("FIN");
            }
        }

    }


