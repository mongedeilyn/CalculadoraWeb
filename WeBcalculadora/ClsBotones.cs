using System;

namespace WeBcalculadora
{
    public class ClsBotones
    {
        private float num1;
        private float num2;
        private string operacion;

        public ClsBotones(float n1, float n2, string op)
        {
            num1 = n1;
            num2 = n2;
            operacion = op.ToLower(); // Normaliza la entrada
        }

        public string Ejecutar()
        {
            switch (operacion)
            {
                case "suma":
                    return ClsOperacion.metodo_sumar(num1, num2).ToString();

                case "resta":
                    return ClsOperacion.metodo_restar(num1, num2).ToString();

                case "multiplicacion":
                    return ClsOperacion.metodo_multiplicar(num1, num2).ToString();

                case "division":
                    if (!ClsValidaciones.ValidarDivision(num2))
                        return "Error: No se puede dividir entre cero.";
                    return ClsOperacion.metodo_dividir(num1, num2).ToString();

                case "potencia 2":
                    return ClsOperacion.metodo_potencia2(num1).ToString();

                case "potencia 3":
                    return ClsOperacion.metodo_potencia3(num1).ToString();

                case "raiz cuadrada":
                    string error = ClsValidaciones.ValidarRaiz(num1.ToString(), out float raiz);
                    if (error != null) return error;
                    return ClsOperacion.metodo_raizcuadrada(raiz).ToString();

                case "factorial":
                    string errFact = ClsValidaciones.ValidarFactorial(num1.ToString(), out int nfact);
                    if (errFact != null) return errFact;
                    return ClsOperacion.metodo_factorial(nfact).ToString();

                case "fibonacci":
                    string errFib = ClsValidaciones.ValidarFibonacci(num1.ToString(), out int nfib);
                    if (errFib != null) return errFib;
                    return ClsOperacion.metodo_fibonacci(nfib).ToString();

                default:
                    return "Operación no reconocida.";
            }
        }
    }
}