using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;

namespace WeBcalculadora
{
    public class ClsOperacion
    {
        // Métodos de operaciones básicas
        public static float metodo_sumar(float v1, float v2)
        {
            return v1 + v2;
        }

        public static float metodo_restar(float v1, float v2)
        {
            return v1 - v2;
        }

        public static float metodo_multiplicar(float v1, float v2)
        {
            return v1 * v2;
        }

        public static float metodo_dividir(float v1, float v2)
        {
            return v2 != 0 ? v1 / v2 : float.NaN;
        }

        // Métodos de operaciones avanzadas
        public static double metodo_potencia2(double v1)
        {
            return Math.Pow(v1, 2);
        }

        public static double metodo_potencia3(double v1)
        {
            return Math.Pow(v1, 3);
        }

        public static double metodo_raizcuadrada(double v1)
        {
            return v1 >= 0 ? Math.Sqrt(v1) : double.NaN;
        }

        public static int metodo_factorial(int n)
        {
            if (n < 0) return -1;
            int resultado = 1;
            for (int i = 1; i <= n; i++)
                resultado *= i;
            return resultado;
        }

        public static int metodo_fibonacci(int n)
        {
            if (n < 0) return -1;
            if (n == 0) return 0;
            if (n == 1) return 1;

            int a = 0, b = 1, temp;
            for (int i = 2; i <= n; i++)
            {
                temp = a + b;
                a = b;
                b = temp;
            }
            return b;
        }
    }
}


