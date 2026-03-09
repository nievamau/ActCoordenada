using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ActCoordenada
{
    public partial class Error : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            lb_Leyenda.Items.Add("Exception: " + Request.QueryString["In"]);
            lb_Leyenda.Items.Add("Message: " + Request.QueryString["Mes"]);
            lb_Leyenda.Items.Add("Source: " + Request.QueryString["So"]);
            lb_Leyenda.Items.Add("TargetSite: " + Request.QueryString["Ta"]);
            lb_Leyenda.Items.Add("Metodo: " + Request.QueryString["Met"]);
        }
    }
}