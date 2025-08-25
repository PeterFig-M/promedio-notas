using System;

namespace promedio_notas
{
    class Program
    {
        static void Main(string[] args)
        {
            int cantidadNotas = 0;
            double suma = 0;






            // pedir al usuario cantidad de notas
            while (true)
            {
                try
                {
                    Console.Write("Ingrese la cantidad de notas a promediar: ");
                    cantidadNotas = Convert.ToInt32(Console.ReadLine());

                    if (cantidadNotas <= 0)
                    {
                        throw new Exception("El numero de notas debe ser mayor que cero");
                    }
                    break;
                }
                catch (FormatException)
                {
                    Console.WriteLine("Error: Debe ingresar un numero entero");
                }
                
            }





            // pedir la notas
            for (int i = 1; i <= cantidadNotas; i++)
            {
                double nota = 0;
                while (true)
                {
                    try
                    {
                        Console.Write($"Ingrese la nota #{i}: ");
                        nota = Convert.ToDouble(Console.ReadLine());

                        if (nota < 0 || nota > 100)
                        {
                            throw new Exception("La nota debe estar entre 0 y 100");
                        }

                        suma += nota;
                        break;
                    }
                    catch (FormatException)
                    {
                        Console.WriteLine("Error: Debe ingresar un numero válido");
                    }
                }
            }






            //Calcular las notas para promedio
            try
            {
                double promedio = suma / cantidadNotas;
                Console.WriteLine($"\nEl promedio de las {cantidadNotas} notas es: {promedio:F2}");
            }
            catch (DivideByZeroException)
            {
                Console.WriteLine("Error: No se puede dividir entre cero");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error inesperado: " + ex.Message);
            }
        }
    }
}

