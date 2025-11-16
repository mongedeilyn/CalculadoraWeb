<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Calculadora.aspx.cs" Inherits="WeBcalculadora.Calculadora" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Calculadora</title>
    <link href="css/Estilo1.css" rel="stylesheet" />
</head>
<body>
    <form id="form1" runat="server">
        <div class="disenodemarco">
            <h1>Calculadora</h1>
            <br />

            <!-- Entrada de valores -->
            <asp:Label ID="Label1" runat="server" Text="Número 1:" />
            <asp:TextBox ID="tvalor1" runat="server" />
            <br />
            <asp:Label ID="Label2" runat="server" Text="Número 2:" />
            <asp:TextBox ID="tvalor2" runat="server" />
            <br /><br />

            <!-- Selector de operación -->
            <asp:Label ID="LabelOperacion" runat="server" Text="Seleccione operación:" />
            <asp:DropDownList ID="Dlista" runat="server" AutoPostBack="true" OnSelectedIndexChanged="Dlista_SelectedIndexChanged">
                <asp:ListItem>Suma</asp:ListItem>
                <asp:ListItem>Resta</asp:ListItem>
                <asp:ListItem>Multiplicacion</asp:ListItem>
                <asp:ListItem>Division</asp:ListItem>
                <asp:ListItem>Potencia 2</asp:ListItem>
                <asp:ListItem>Potencia 3</asp:ListItem>
                <asp:ListItem>Raiz Cuadrada</asp:ListItem>
                <asp:ListItem>Factorial</asp:ListItem>
                <asp:ListItem>Fibonacci</asp:ListItem>
            </asp:DropDownList>
            <br /><br />

            <!-- Botón para ejecutar -->
            <asp:Button ID="bresultado" runat="server" Text="=" OnClick="bresultado_Click" />
            <asp:Button ID="bclear" runat="server" Text="C" OnClick="bclear_Click" />
            <br /><br />

            <!-- Resultado -->
            <asp:Label ID="lresultado" runat="server" Font-Size="XX-Large" ForeColor="Red" />
            <br />
        </div>
    </form>
</body>
</html>