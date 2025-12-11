using Microsoft.Data.SqlClient;

namespace FarmaciaCarol
{
    public class Conexion
    {
        private readonly string _connectionString;

        public Conexion()
        {
            _connectionString =
                @"Server=YAFRE-23\SQLEXPRESS;Database=FarmaciaInventario;Trusted_Connection=True;TrustServerCertificate=True;";
        }

        public SqlConnection GetConnection()
        {
            return new SqlConnection(_connectionString);
        }
    }
}
