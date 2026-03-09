using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Text;
using System.Data.Sql;
using System.Data.SqlClient;
using System.Data.SqlTypes;

namespace ActCoordenada
{
    public partial class Inicio : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                lbl_Leyenda.Visible = false;

                //obtenemos el usuario de autenticacion
                string patron2 = @"\";
                string usuario = Request.ServerVariables["AUTH_USER"];
                string[] usuario_cortado;
                usuario_cortado = usuario.Split(patron2[0]);
                usuario = usuario_cortado[1];

                //string usuario = "nievamau";
                Session["usuario"] = usuario;

                lbl_Bienvenida.Text = "¡Bienvenido! usuario: " + usuario;

            }
            catch (Exception Exc)
            {
                Response.Redirect("Error.aspx?In=" + Exc.GetType().ToString() + "&Mes=" + Exc.Message + "&So=" + Exc.Source + "&Ta=" + Exc.TargetSite + "&Met=Page_Load", false);
            }
        }

        //-------------------------------------------------------------------------------------
        //metodo que valida si el usuario logueado esta habilitado
        //-------------------------------------------------------------------------------------
        protected int ValidaAdministrador()
        {
            try
            {

                string Cadena_Conexion = ConfigurationManager.ConnectionStrings["BaseUsuarios"].ConnectionString;
                string Consulta = "select Permisos.idUsuario,Permisos.Cambio_Pin from Permisos inner join Usuarios on Permisos.idUsuario=Usuarios.idUsuario where Usuarios.UsuarioRed='" + Session["usuario"].ToString() + "'";

                SqlDataAdapter da_Usuario = new SqlDataAdapter(Consulta, Cadena_Conexion);
                da_Usuario.SelectCommand.CommandType = CommandType.Text;

                //crear un objeto dataset
                DataSet ds_Usuario = new DataSet();

                da_Usuario.Fill(ds_Usuario, "USUARIOS");

                if (ds_Usuario.Tables[0].Rows.Count >= 1)
                {
                    if (ds_Usuario.Tables[0].Rows[0]["Cambio_Pin"].ToString() == "2")
                    {
                        Session["idUsuario"] = ds_Usuario.Tables[0].Rows[0]["idUsuario"].ToString();
                        return 1;
                    }
                    else
                        return 0;
                }
                else
                    return -1;
            }
            catch (Exception Exc)
            {
                Response.Redirect("Error.aspx?In=" + Exc.GetType().ToString() + "&Mes=" + Exc.Message + "&So=" + Exc.Source + "&Ta=" + Exc.TargetSite + "&Met=ValidaAdministrador", false);
                return -1;
            }
        }

        //-------------------------------------------------------------------------------------
        //metodo del boton de ingreso al sistema
        //-------------------------------------------------------------------------------------
        protected void btn_Ingresar_Click(object sender, EventArgs e)
        {
            try
            {

                if (ValidaAdministrador() == 1)
                {
                    Response.Redirect("Grilla.aspx", false);
                }
                else
                {
                    lbl_Leyenda.Visible = true;
                    lbl_Leyenda.Text = "El Usuario no esta habilitado para ingresar, por favor ponganse en contacto con el administrador del sitio.";
                }
            }
            catch (Exception Exc)
            {
                Response.Redirect("Error.aspx?In=" + Exc.GetType().ToString() + "&Mes=" + Exc.Message + "&So=" + Exc.Source + "&Ta=" + Exc.TargetSite + "&Met=btn_Ingresar_Click", false);

            }
        }


       
    }
}