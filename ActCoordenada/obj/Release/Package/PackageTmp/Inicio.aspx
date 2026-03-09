<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Inicio.aspx.cs" Inherits="ActCoordenada.Inicio" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <link href="Styles/bootstrap.min.css" rel="stylesheet" type="text/css" />
    <link href="Styles/Encabezado.css" rel="stylesheet" type="text/css" />
    <link href="Styles/Inicio.css" rel="stylesheet" type="text/css" />

    <title>Registro de Actualizacion de Coordenada</title>
</head>
<body>
    <form id="form1" runat="server">
     <div>
    <img id="img_Logo" src="img/logo_telefonica_blanco2.gif"/>
    <legend>
        <h3>Registro de Actualizacion de Coordenada</h3>
    </legend>
    </div>
    <br />
    <br />
    <div class="jumbotron">
      <div id="div_Cont_Bienvenida" class="container" align="center">
        <h1>
            <asp:Label ID="lbl_Bienvenida" runat="server"></asp:Label>
        </h1>
        <p></p>
        <br />
        <br />
          <p><asp:LinkButton ID="btn_Ingresar" runat="server" class="btn btn-primary btn-lg" 
                  onclick="btn_Ingresar_Click" >Ingresar al sistema</asp:LinkButton></p>
      </div>
      <br />
      <br/>
      <div id="div_Cont_Alert" class="container" align="center">
            <asp:Label ID="lbl_Leyenda" runat="server" class="alert alert-info"></asp:Label>
      </div>
    </div>
    </form>
</body>
</html>
