using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace PhanDucThe_200123915.DataBase
{
    public class Connection
    {
        static string connStr = ConfigurationManager.ConnectionStrings["ShopConnection"].ConnectionString;
        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connStr);
        }
    }
}