using System;
//using System.Data.SqlClient;
using Microsoft.Data.SqlClient;

namespace Ordering_Sorono_IT13.Data
{
    public class DBConnection
    {
 
        private static string strConnString = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=DB_Ordering_Sorono_IT13;Integrated Security=True;Encrypt=True";

        public static SqlConnection GetConnection()
        {
            try
            {
                SqlConnection conn = new SqlConnection(strConnString);
                return conn;
            }
            catch (Exception ex)
            {
                throw new Exception("Error connecting to database: " + ex.Message);
            }
        }

        // Method to test the connection
        public static bool TestConnection()
        {
            try
            {
                using (SqlConnection conn = GetConnection())
                {
                    conn.Open();
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }
    }
}