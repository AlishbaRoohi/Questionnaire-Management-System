using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace DB_Project___Web
{
    public partial class Results : Page
    {
        DAL dal = new DAL();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Request.Cookies["id"] == null)
            {
                Response.Redirect("/Account/Login");
            }
            if (IsPostBack) return;
            dal.connect();
            filldata();


            MySqlDataReader reader = dal.getQs(Request.QueryString["id"]);
             while(reader.Read())
             {
                 title.InnerText = (string)reader["title"];
                 description.InnerText = (string)reader["description"];
             }
        }

        public void filldata()
        {
            MySqlDataReader reader = dal.checking(Request.QueryString["id"]);
            ResultsRepeater.DataSource = reader;
            ResultsRepeater.DataBind();
            reader.Close();
            
        }

        public void mcqValueChange(object sender, EventArgs e)
        {
            dal.connect();
            RadioButton radioButton = (RadioButton)sender;

            string answer = radioButton.Attributes["answer"];
            string mcqId = radioButton.Attributes["mcqid"];
            dal.insert_answer(mcqId,answer,"1" );
            //Add into DB
            
        }
    }
}