using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace DB_Project___Web
{
    public partial class allquestionnaires : Page
    {
        DAL dal = new DAL();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Request.Cookies["id"] == null)
            {
                Response.Redirect("/Account/Login");
            }
            dal.connect();
            filldata();
        }
        public void filldata()
        {
            MySqlDataReader reader = dal.getquestionnaire();
            Repeatquestionnairedetail.DataSource = reader;
            Repeatquestionnairedetail.DataBind();
            reader.Close();

        }
      
    }
}