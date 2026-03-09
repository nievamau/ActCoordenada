<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Error.aspx.cs" Inherits="ActCoordenada.Error" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <link href="Styles/bootstrap.min.css" rel="stylesheet" type="text/css" />
    <link href="Styles/Encabezado.css" rel="stylesheet" type="text/css" />
    <link href="Styles/Error.css" rel="stylesheet" type="text/css" />

    <title>Registro de Actualizacion de Coordenada</title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
        <div>
            <img id="img_Logo" src="img/logo_telefonica_blanco2.gif"/>
            <legend>
            <h3>Registro de Actualizacion de Coordenada</h3>
            </legend>
            <div id="div_Contenedor" class="container" align="center">
            <h4 class="alert alert-info">Ocurrio un error inesperado:</h4>
                <asp:ListBox ID="lb_Leyenda" runat="server" class="alert alert-info"></asp:ListBox>
            <br />
            <br />
            <asp:Button ID="btn_Volver" class="btn btn-default" runat="server" Text="Volver" href="Inicio.aspx"/>
            </div>
        </div>
    </div>
    </form>
</body>
</html>
