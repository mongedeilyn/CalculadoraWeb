using System;
using System.Web.UI;

namespace WeBcalculadora
{
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void btnIniciarSesion_Click(object sender, EventArgs e)
        {
            // Simula inicio de sesión sin validar
            Session["UsuarioLogueado"] = "invitado";
            Response.Redirect("Calculadora.aspx");
        }
    }
}