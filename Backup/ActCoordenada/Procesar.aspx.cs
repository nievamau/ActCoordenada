using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Data.Sql;
using System.Data;
using System.Configuration;

namespace ActCoordenada
{
    public partial class Procesar : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {

                string[] vec_id = PreviousPage.string_id.Split(',');

                string Cadena_Conexion = ConfigurationManager.ConnectionStrings["BaseURII"].ConnectionString;

                SqlConnection Conexion = new SqlConnection(Cadena_Conexion);
                string SqlConsulta = "sp_ActualizaEstadoCota";

                foreach (string aux in vec_id)
                {
                    Conexion.Open();
                    SqlCommand Comando = new SqlCommand(SqlConsulta, Conexion);
                    Comando.CommandType = CommandType.StoredProcedure;
                    Comando.Parameters.Add("@id", SqlDbType.BigInt).Value = long.Parse(aux);
                    string resultado = Comando.ExecuteNonQuery().ToString();
                    Conexion.Close();
                }

                Response.Redirect("Grilla.aspx",false);

            }
            catch (Exception Exc)
            {
                Response.Redirect("Error.aspx?In=" + Exc.GetType().ToString() + "&Mes=" + Exc.Message + "&So=" + Exc.Source + "&Ta=" + Exc.TargetSite + "&Met=Page_Load", false);
            }
        }
    }
}