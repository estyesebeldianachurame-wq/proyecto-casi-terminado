using System.Data.SqlClient;

namespace SIRAT
{
    public class ConexionBD
    {
        private static string cadena =
            @"Server=.\SQLEXPRESS;Database=BD_SIRAT_2;
              Integrated Security=True;TrustServerCertificate=True;";

        public static SqlConnection Conectar()
        {
            return new SqlConnection(cadena);
        }
    }
}





    
