using Microsoft.Data.SqlClient;

namespace FarmaciaCarol
{
    public class Conexion
    {
        private readonly string _connectionString;

        public Conexion()
        {
            // Ajusta el server si lo necesitas (ej: "YAFRE-23\\SQLEXPRESS")
            _connectionString = @"Server=.;Database=FarmaciaInventario;Trusted_Connection=True;TrustServerCertificate=True;";
        }

        // Nombre público GetConnection() — usado por todo el proyecto
        public SqlConnection GetConnection()
        {
            return new SqlConnection(_connectionString);
        }
    }
}
