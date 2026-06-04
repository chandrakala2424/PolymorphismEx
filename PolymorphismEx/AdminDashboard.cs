using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PolymorphismEx
{
    public class AdminDashboard : DashboardBase
    {
        public override string GetPage()
        {
            return "AdminDashboard.aspx";
        }
    }
}