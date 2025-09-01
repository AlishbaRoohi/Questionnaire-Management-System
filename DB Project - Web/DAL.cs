using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using MySql.Data.MySqlClient;
using DB_Project___Web.Models;


namespace DB_Project___Web
{

    public class DAL
    {
        static MySqlConnection con = null;
        MySqlCommand cmd;
        string str;

        public void connect()
        {
            if (con == null)
            {
                con = new MySqlConnection("Data Source=127.0.0.1;Database=project;User ID=root;Password=");
                con.Open();
            }
        }

        public String createQustionaire(String tid,String title, String description)
        {

            cmd = new MySqlCommand("insert into questionnaire(tid,title,description)values(" +tid+ ",'" + title + "','" + description + "');", con);
            cmd.ExecuteNonQuery();

            cmd = new MySqlCommand("SELECT * FROM questionnaire order by qid desc;", con);
            MySqlDataReader reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                String qid = ((int)reader["qid"]).ToString();
                reader.Close();
                return qid;

            }
            return "1";
           
        }

        public void createmcqs(String id, String qs, String option_a, String option_b, String option_c, String ans)
        {
            cmd = new MySqlCommand("insert into mcqs(qid,qs,option_a,option_b,option_c,ans)values( '" + id + "','" + qs + "','" + option_a + "','" + option_b + "','" + option_c + "','" + ans + "');", con);
            cmd.ExecuteNonQuery();

        }

        public void insert_answer(String mcq_id, String ans, String st_id)
        {
            cmd = new MySqlCommand("delete from answer where st_id=1 and mcq_id=" + mcq_id, con);
            cmd.ExecuteNonQuery();

            cmd = new MySqlCommand("insert into answer(mcq_id,answer,st_id)values('" + mcq_id + "','" + ans + "', 1 );", con);
            cmd.ExecuteNonQuery();
        }

        public MySqlDataReader getmcqs(String id)
        {
            if (id == null)
            {
                id = "1";
            }
            cmd = new MySqlCommand("select * from mcqs where qid=" + id, con);
            MySqlDataReader reader = cmd.ExecuteReader();

            return reader;


        }

        public MySqlDataReader getQs(String id)
        {
            if (id == null)
            {
                id = "1";
            }
            cmd = new MySqlCommand("select * from questionnaire where qid=" + id, con);
            MySqlDataReader reader = cmd.ExecuteReader();

            return reader;


        }
        public MySqlDataReader getquestionnaire()
        {
            cmd = new MySqlCommand("select * from questionnaire ", con);
            MySqlDataReader reader = cmd.ExecuteReader();

            return reader;


        }
        public void close()
        {
            con.Close();
        }


        public MySqlDataReader checking( String q_id )
        {
            if (q_id == null)
            {
                q_id = "1";
            }
            cmd = new MySqlCommand("SELECT a.st_id,s.name,s.roll_number, SUM((a.answer=m.ans)) as obtain_marks  FROM answer as a JOIN mcqs as m on a.mcq_id = m.mcq_id JOIN student as s on a.st_id = s.st_id where qid = " + q_id + " group by st_id ", con);
            MySqlDataReader reader = cmd.ExecuteReader();

            return reader;

        }

        public ApplicationUser find(String username, String password)
        {
            ApplicationUser user = null;
            cmd = new MySqlCommand("SELECT * from teacher where username='"+username+"' and password = '"+password+"';", con);
            MySqlDataReader reader = cmd.ExecuteReader();

            while(reader.Read())
            {
                user= new ApplicationUser();
                user.Id = ((int) reader["id"]).ToString();
                user.UserName = username;

            }
            reader.Close();

            return user;

        }

    }
}