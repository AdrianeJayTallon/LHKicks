using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using L_HApparel.Forms;

namespace L_HApparel.Classes
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            try
            {
                DatabaseHelper.EnsureUserTaskPermissionSchema();
                DatabaseHelper.EnsureProductImageSchema();
                DatabaseHelper.EnsureAttendanceSchema();
                DatabaseHelper.EnsureStockReturnSchema();
            }
            catch
            {
                // Ignore startup schema mismatches; login can still proceed with legacy data.
            }

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new LoginForm());
        }
    }
}
