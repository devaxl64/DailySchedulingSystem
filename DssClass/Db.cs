using MySql.Data.MySqlClient;

namespace DssClass
{
    public class Db
    {
        public static string StrConn {  get; set; }
        public static MySqlCommand Openn(string strConn)
        {
            MySqlCommand cmd = new MySqlCommand();
            StrConn = strConn;
            strConn = $@"server=127.0.0.1;database='dssdb;user=root;password=";
            MySqlConnection cn = new MySqlConnection();
            cn.ConnectionString = strConn;
            try
            {
                cn.Open();
                cmd.Connection = cn;
            }
            catch (MySqlException ex)
            {
                Console.WriteLine(ex.Message);
            }
            return cmd;
        }
    }
}
