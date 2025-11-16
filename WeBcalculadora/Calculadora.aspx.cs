using System;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WeBcalculadora
{
    public partial class Calculadora : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        // Botón limpiar
        protected void bclear_Click(object sender, EventArgs e)
        {
            tvalor1.Text = "";
            tvalor2.Text = "";
            lresultado.Text = "";
            tvalor2.Enabled = true;
            Dlista.ClearSelection();
        }

        // Botón resultado principal
        protected void bresultado_Click(object sender, EventArgs e)
        {
            if (Dlista.SelectedIndex < 0)
            {
                lresultado.Text = "Seleccione una operación.";
                return;
            }

            string operacion = Dlista.SelectedItem.Text;
            float v1, v2;
            string error = ClsValidaciones.ValidarOperacion(tvalor1.Text, tvalor2.Text, out v1, out v2, operacion);

            if (error != null)
            {
                lresultado.Text = error;
                return;
            }

            ClsBotones ejecutar = new ClsBotones(v1, v2, operacion);
            lresultado.Text = $"Resultado ({operacion}): {ejecutar.Ejecutar()}";
        }

        // Evento para desactivar tvalor2 si no se necesita
        protected void Dlista_SelectedIndexChanged(object sender, EventArgs e)
        {
            string operacion = Dlista.SelectedItem.Text.ToLower();

            if (operacion == "potencia 2" || operacion == "potencia 3" ||
                operacion == "raiz cuadrada" || operacion == "factorial" ||
                operacion == "fibonacci")
            {
                tvalor2.Enabled = false;
                tvalor2.Text = "";
            }
            else
            {
                tvalor2.Enabled = true;
            }
        }
    }
}