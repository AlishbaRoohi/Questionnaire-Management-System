using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

namespace DB_Project___Web
{
    public partial class TeacherQuestion : Page
    {
        DAL dal = new DAL();

        string teacherId;
       
        protected void Page_Load(object sender, EventArgs e)
        
        {
            if (Request.Cookies["id"] == null)
            {
                Response.Redirect("/Account/Login");
            }
            teacherId =(string) Request.Cookies["id"].Value;
            dal.connect();
           
            //CreateBtn.Click += new EventHandler(btnLogin_Click);
            fillData();
        }
        public void fillData()
        
        {
            if (null == Request.QueryString["id"]) return;
           MySqlDataReader reader =  dal.getmcqs(Request.QueryString["id"]);
           RepeatInformation.DataSource = reader;
           RepeatInformation.DataBind();
           reader.Close();
            reader = dal.getQs(Request.QueryString["id"]);
            if(reader.Read())
            {
                title.Text = (string)reader["title"];
                description.Text = (string)reader["description"];
            }
            reader.Close();

        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            // Here's where you do stuff.
           String qid =  dal.createQustionaire(Request.Cookies["id"].Value,title.Text.ToString(), description.Text.ToString());
           Response.Redirect("/TeacherQuestion?id=" + qid);
        }
        protected void btnmcqs_Click(object sender, EventArgs e)
        {
            // Here's where you do stuff.
            dal.createmcqs(Request.QueryString["id"], qss.Text.ToString(), option_a.Text.ToString(), option_b.Text.ToString(), option_c.Text.ToString(), ans.Text.ToString());
            fillData();
        }
   
    }

}