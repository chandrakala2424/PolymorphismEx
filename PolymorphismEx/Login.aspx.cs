using System;

namespace PolymorphismEx
{
    public partial class Login : System.Web.UI.Page
    {
        protected void btnLogin_Click(object sender, EventArgs e)
        {
            DashboardBase obj;

            if (ddlRole.SelectedValue == "Admin")
            {
                obj = new AdminDashboard();
            }
            else
            {
                obj = new EmployeeDashboard();
            }

            string page = obj.GetPage();

            Response.Redirect(page);
        }
    }
}