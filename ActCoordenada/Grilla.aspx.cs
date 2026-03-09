using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Data.SqlTypes;
using System.Data.SqlClient;
using System.IO;
using System.Xml;
using System.Text.RegularExpressions;
using System.Text;

namespace ActCoordenada
{
    public partial class Grilla : System.Web.UI.Page
    {
        public String string_id
        {
            get
            {
                return txt_Ids.Value;
            }
        }
            
        
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (Session["usuario"]==null)
                    Response.Redirect("Inicio.aspx", false);

                CreaXML();
                
            }
            catch (Exception Exc)
            {
                Response.Redirect("Error.aspx?In=" + Exc.GetType().ToString() + "&Mes=" + Exc.Message + "&So=" + Exc.Source + "&Ta=" + Exc.TargetSite + "&Met=Page_Load", false);
            }
        }

        //-------------------------------------------------------------------------------------
        //metodo que crea el archivo xml para la grilla
        //-------------------------------------------------------------------------------------
        public void CreaXML()
        {
            try
            {
                string Cadena_Conexion = ConfigurationManager.ConnectionStrings["BaseURII"].ConnectionString;
                string consultaSql = "select * from v_HistoricoCambioPin";

                SqlDataAdapter da_lst = new SqlDataAdapter(consultaSql, Cadena_Conexion);
                da_lst.SelectCommand.CommandType = CommandType.Text;

                //crear un objeto dataset
                DataSet ds = new DataSet();

                //lleno el dataset
                da_lst.Fill(ds, "URII");


                XmlTextWriter writer = new XmlTextWriter(Server.MapPath("Consultas/" + Session["usuario"] + ".xml"), System.Text.Encoding.UTF8);

                writer.Formatting = Formatting.None;

                //int cantidad_filas=0;
                //begin to write the xml document. This creates the xml declaration with the version attribute
                //set to "1.0".
                writer.WriteStartDocument();
                writer.WriteStartElement("rows");

                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    writer.WriteStartElement("row");
                    writer.WriteAttributeString("id", Convert.ToString(i + 1));
                    writer.WriteElementString("cell", "0");
                    writer.WriteElementString("cell", ds.Tables[0].Rows[i]["id"].ToString());
                    writer.WriteElementString("cell", ds.Tables[0].Rows[i]["Fecha"].ToString());
                    writer.WriteElementString("cell", ds.Tables[0].Rows[i]["Ani"].ToString());
                    writer.WriteElementString("cell", ds.Tables[0].Rows[i]["Miga"].ToString());
                    writer.WriteElementString("cell", ds.Tables[0].Rows[i]["UA viejo"].ToString());
                    writer.WriteElementString("cell", ds.Tables[0].Rows[i]["TID viejo"].ToString());
                    writer.WriteElementString("cell", ds.Tables[0].Rows[i]["UA nuevo"].ToString());
                    writer.WriteElementString("cell", ds.Tables[0].Rows[i]["TID nuevo"].ToString());
                    writer.WriteElementString("cell", ds.Tables[0].Rows[i]["MotivoCambioPin"].ToString());
                    writer.WriteElementString("cell", "Sin actualizar");
                    writer.WriteElementString("cell", ds.Tables[0].Rows[i]["Usuario"].ToString());
                    writer.WriteEndElement();

                }

                writer.WriteEndElement();
                //now flush the contents of the stream.
                writer.Flush();
                //close the text writerj and write the xml file.
                writer.Close();
            }
            catch (Exception Exc)
            {
                Response.Redirect("Error.aspx?In=" + Exc.GetType().ToString() + "&Mes=" + Exc.Message + "&So=" + Exc.Source + "&Ta=" + Exc.TargetSite + "&Met=CreaXML", false);
            }

        }

        protected void Timer1_Tick(object sender, EventArgs e)
        {
            //Label1.Text = DateTime.Now.ToString();
        }
    }
}