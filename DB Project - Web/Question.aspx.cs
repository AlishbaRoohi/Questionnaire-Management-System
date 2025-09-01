using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace DB_Project___Web
{
    public partial class Question : Page
    {
        DAL dal = new DAL();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;
            dal.connect();
            filldata();



        }

        public void filldata()
        {
            MySqlDataReader reader = dal.getmcqs(Request.QueryString["id"]);
            StudentQuestion.DataSource = reader;
            StudentQuestion.DataBind();
            reader.Close();
            reader = dal.getQs(Request.QueryString["id"]);
            while (reader.Read())
            {
                title.InnerText = (string)reader["title"];
                description.InnerText = (string)reader["description"];
            }
            reader.Close();
        }

        public void mcqValueChange(object sender, EventArgs e)
        {
            dal.connect();
            RadioButton radioButton = (RadioButton)sender;

            string answer = radioButton.Attributes["answer"];
            string mcqId = radioButton.Attributes["mcqid"];
            string studentId = Request.QueryString["student"];
            if (null == studentId) studentId = "1";
            dal.insert_answer(mcqId, answer, studentId);
            //Add into DB

        }
    }
}