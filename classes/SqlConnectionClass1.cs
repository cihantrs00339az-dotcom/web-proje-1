using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace web_proje_1.classes
{
    public class SqlConnectionClass1
    {
        public static SqlConnection connection = new SqlConnection("Data Source=CIHANTUNASARı;Initial Catalog=koçluk;Integrated Security=True;TrustServerCertificate=True");

        public static void checkConnection() 
        {
            if (connection.State==System.Data.ConnectionState.Closed) 
            {
                connection.Open();
            }
            else
            {

            }
        }
    }
}