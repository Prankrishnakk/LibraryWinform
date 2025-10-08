using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibrarayWindowsForm.Config
{
    public static class AppConfig
    {
        public static string ConnectionString { get; private set; }

        public static void Init()
        {
            ConnectionString = ConfigurationManager.ConnectionStrings["LibraryDB"].ConnectionString;
        }

    }
}
