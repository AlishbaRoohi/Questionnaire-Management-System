using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace DB_Project___Web
{
    public partial class _Default : Page
    {
        DAL dal = new DAL();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Request.Cookies["id"] == null)
            {
                Response.Redirect("/Account/Login");
            }
            dal.connect();

        }
    }
}