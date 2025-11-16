using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WeBcalculadora
{
    public class ClsValidaciones
    {
        // Valida si un texto puede convertirse en float
        public static bool EsNumero(string texto, out float numero)
        {
            return float.TryParse(texto, out numero);
        }

        // Valida si un texto puede convertirse en entero positivo
        public static bool EsEnteroPositivo(string texto, out int numero)
        {
            return int.TryParse(texto, out numero) && numero >= 0;
        }

        // Valida si el divisor es distinto de cero
        public static bool ValidarDivision(float divisor)
        {
            return divisor != 0;
        }

        // Valida ambos valores como flotantes, adaptado según operación
        public static string ValidarOperacion(string texto1, string texto2, out float v1, out float v2, string operacion)
        {
            v2 = 0;

            if (!EsNumero(texto1, out v1))
                return "Ingrese un número válido en el campo 1.";

            string op = operacion.ToLower();

            // Operaciones que solo requieren un número
            if (op == "potencia 2" || op == "potencia 3" ||
                op == "raiz cuadrada" || op == "factorial" ||
                op == "fibonacci")
            {
                return null;
            }

            // Operaciones que requieren dos números
            if (!EsNumero(texto2, out v2))
                return "Ingrese un número válido en el campo 2.";

            if (op == "division" && !ValidarDivision(v2))
                return "No se puede dividir entre cero.";

            return null; // Sin errores
        }

        // Valida entrada para factorial
        public static string ValidarFactorial(string texto, out int valor)
        {
            if (!EsEnteroPositivo(texto, out valor))
                return "El factorial solo acepta enteros positivos.";

            return null;
        }

        // Valida entrada para Fibonacci
        public static string ValidarFibonacci(string texto, out int valor)
        {
            if (!EsEnteroPositivo(texto, out valor))
                return "Fibonacci solo acepta enteros positivos.";

            return null;
        }

        // Valida raíz cuadrada (solo números >= 0)
        public static string ValidarRaiz(string texto, out float valor)
        {
            if (!EsNumero(texto, out valor))
                return "Ingrese un número válido.";
            if (valor < 0)
                return "No se puede calcular la raíz de un número negativo.";

            return null;
        }
    }
}