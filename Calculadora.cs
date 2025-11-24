using System;
using System.Reflection.Metadata;
using System.Security.Cryptography.X509Certificates;
namespace calculadoraCmd
{
    class Calculadora
    {
        static void Main(string[] args)
        {


            while (true)// Bucle para permitir múltiples operaciones
            {
                EjecutarCalculadora();// Llama a la función que ejecuta la calculadora
                Console.WriteLine("¿Desea realizar otra operación? (s/n):");
                string respuesta = Console.ReadLine()?.Trim().ToLower()??"";// Lee la respuesta del usuario, limpiando espacios y convirtiendo a minúsculas además de manejar posibles nulls
                if (respuesta != "s")
                {
                    break;
                }
            }

            static void EjecutarCalculadora()// Función que realiza las operaciones de la calculadora
            {
                double num1, num2;// Declara dos variables para los números se usa duble para permitir decimales
                string operacion;// Declara una variable para la operación
                Console.WriteLine("Ingrese el primer número:");
                num1 = Convert.ToDouble(Console.ReadLine());// Convierte la entrada del usuario a double

                Console.WriteLine("Ingrese el segundo número:");
                num2 = Convert.ToDouble(Console.ReadLine());

                Console.WriteLine("Ingrese la operación (+, -, *, /):");
                operacion = Console.ReadLine()?.Trim()??"";// Lee la operación del usuario limpiando espacios y manejando posibles nulls

                if (operacion == "+")// Realiza la operación según la entrada del usuario
                {
                    Console.WriteLine($"El resultado de la suma es: {num1 + num2}");// Interpolación de cadenas para mostrar el resultado
                }else if (operacion == "-")//  Realiza la operación según la entrada del usuario
                {
                    Console.WriteLine($"El resultado de la resta es: {num1 - num2}");// Interpolación de cadenas para mostrar el resultado
                }else if (operacion == "*")
                {
                    Console.WriteLine($"El resultado de la multiplicación es: {num1 * num2}");
                }else if (operacion == "/")
                {
                    if (num2 == 0)// Manejo de división por cero
                    {
                        Console.WriteLine("Error: División por cero no permitida.");// Mensaje de error
                    }
                    else
                    {
                        Console.WriteLine($"El resultado de la división es: {num1 / num2}");
                    }
                }
                else// Manejo de operación inválida
                {
                Console.WriteLine("Operación no válida. Use +, -, *, /");// Mensaje de error
                }
            }
        }
    }
}