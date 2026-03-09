<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Grilla.aspx.cs" Inherits="ActCoordenada.Grilla" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <link href="Styles/bootstrap.min.css" rel="stylesheet" type="text/css" />
    <link href="Styles/style_DhtmlxGrid/dhtmlxgrid.css" rel="stylesheet" type="text/css" />
    <link href="Styles/style_DhtmlxGrid/dhtmlxcombo.css" rel="stylesheet" type="text/css" />
    <link href="Styles/style_DhtmlxGrid/dhtmlxgrid_hmenu.css" rel="stylesheet" type="text/css" />
    <link href="Styles/style_DhtmlxGrid/dhtmlx.css" rel="stylesheet" type="text/css" />
    <link href="Styles/Encabezado.css" rel="stylesheet" type="text/css" />
    <link href="Styles/Grilla.css" rel="stylesheet" type="text/css" />
    
    <script src="Scripts/script_Dhtmlx/Combobox/dhtmlxcombo.js" type="text/javascript"></script>
    <script src="Scripts/script_Dhtmlx/Grid/dhtmlxcommon.js" type="text/javascript"></script>
    <script src="Scripts/script_Dhtmlx/Grid/dhtmlxgridcell.js" type="text/javascript"></script>
    <script src="Scripts/script_Dhtmlx/Grid/dhtmlxgrid.js" type="text/javascript"></script>
    <script src="Scripts/script_Dhtmlx/Grid/dhtmlxgrid_excell_cntr.js" type="text/javascript"></script>
    <script src="Scripts/script_Dhtmlx/Grid/dhtmlxgrid_filter.js" type="text/javascript"></script>
    <script src="Scripts/script_Dhtmlx/Grid/dhtmlxgrid_hmenu.js" type="text/javascript"></script>
    <script src="Scripts/script_Dhtmlx/Grid/dhtmlxgrid_splt.js" type="text/javascript"></script>
    <script src="Scripts/script_Dhtmlx/Grid/dhtmlxgrid_srnd.js" type="text/javascript"></script>
    <script src="Scripts/Grilla.js" type="text/javascript"></script>

    <title>Registro de Actualizacion de Coordenada</title>
</head>
<body>
    <form id="form1" runat="server">

    <div>
    <div>
        <asp:Image ID="img_Logo" runat="server" ImageUrl="img/logo_telefonica_blanco2.gif" />
    
    
        <h3>Registro de Actualizacion de Coordenada</h3>
    
    </div>
     <div id="gridbox"></div>
    
    <script type="text/javascript">
        dhx_globalImgPath = "Styles/imgs/";
        
        mygrid = new dhtmlXGridObject('gridbox');
        mygrid.setImagePath("Styles/imgs/");
        mygrid.setHeader("&nbsp,ID,Fecha,Ani,Miga,UA Viejo,TID Viejo,UA Nuevo,TID Nuevo,Motivo de cambio de Pin,Estado COTA,Usuario");
        mygrid.attachHeader("#master_checkbox,&nbsp,#text_filter,#text_filter,&nbsp,&nbsp,&nbsp,&nbsp,&nbsp,#select_filter_strict,&nbsp,&nbsp");
        mygrid.setInitWidths("50,40,180,170,60,75,75,75,75,250,100,100");
        mygrid.setColAlign("left,left,left,left,left,left,left,left,left,left,left,left");
        mygrid.setColTypes("ch,txt,txt,txt,txt,txt,txt,txt,txt,txt,txt,txt");
        mygrid.setColSorting("na,int,date,str,str,&nbsp,&nbsp,&nbsp,&nbsp,str,&nbsp,str");
        mygrid.setColumnColor("#CCE2FE");

        mygrid.init();
        mygrid.enableHeaderMenu();
        mygrid.enableEditEvents(false,false,false);
        mygrid.enableSmartRendering(true);
        mygrid.enableMultiselect(true);
        
        mygrid.setSkin("dhx_terrace");
        mygrid.loadXML("Consultas/"+"<%=Session["usuario"]%>"+".xml");
    </script>
    </div>

    <div class="btn-group pull-right">
    <button type="button" class="btn btn-primary btn_l" onclick="Registrar()" >Registrar Cambio</button>
    
    </div>
    <input id="txt_Ids" type="text" runat="server" />
    <asp:Button ID="btn_Redirige" runat="server" Text="Button" PostBackUrl="~/Procesar.aspx"/>

    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
     <asp:Timer ID="Timer1" runat="server" Interval="300000" ontick="Timer1_Tick"></asp:Timer>
    
    
    </form>
</body>
</html>
