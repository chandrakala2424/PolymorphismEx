using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PolymorphismEx
{
    public class DashboardBase
    {
        public virtual string GetPage()
        {
            return "EmployeeDashboard.aspx";
        }
    }
}