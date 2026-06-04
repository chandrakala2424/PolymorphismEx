using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PolymorphismEx
{
    public class EmployeeDashboard : DashboardBase
    {
        public override string GetPage()
        {
            return "EmployeeDashboard.aspx";
        }


    }
}  