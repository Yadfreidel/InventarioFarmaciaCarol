using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;

namespace FarmaciaCarol
{
    public class MedicamentoRepository
    {
        private readonly Conexion _cx = new Conexion();

        public void Insert(Medicamento m)
        {
            using var con = _cx.GetConnection();
            con.Open();

            var cmd = new SqlCommand(@"
                INSERT INTO Medicamento (Codigo, NombreComercial, PrincipioActivo, Concentracion, RequiereReceta, Categoria, PrecioUnitario)
                VALUES (@Codigo, @Nombre, @Principio, @Concentracion, @Receta, @Categoria, @Precio)", con);

            cmd.Parameters.AddWithValue("@Codigo", m.Codigo);
            cmd.Parameters.AddWithValue("@Nombre", m.NombreComercial);
            cmd.Parameters.AddWithValue("@Principio", m.PrincipioActivo ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@Concentracion", m.Concentracion ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@Receta", m.RequiereReceta);
            cmd.Parameters.AddWithValue("@Categoria", m.Categoria ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@Precio", m.PrecioUnitario);

            cmd.ExecuteNonQuery();
        }

        public void Update(Medicamento m)
        {
            using var con = _cx.GetConnection();
            con.Open();

            var cmd = new SqlCommand(@"
                UPDATE Medicamento SET 
                    NombreComercial=@Nombre, PrincipioActivo=@Principio, Concentracion=@Concentracion, 
                    RequiereReceta=@Receta, Categoria=@Categoria, PrecioUnitario=@Precio
                WHERE Codigo=@Codigo", con);

            cmd.Parameters.AddWithValue("@Codigo", m.Codigo);
            cmd.Parameters.AddWithValue("@Nombre", m.NombreComercial);
            cmd.Parameters.AddWithValue("@Principio", m.PrincipioActivo ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@Concentracion", m.Concentracion ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@Receta", m.RequiereReceta);
            cmd.Parameters.AddWithValue("@Categoria", m.Categoria ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@Precio", m.PrecioUnitario);

            cmd.ExecuteNonQuery();
        }

        public void Delete(string codigo)
        {
            using var con = _cx.GetConnection();
            con.Open();

            // Primero borrar lotes y ventas si existen por FK
            var cmdDelVentas = new SqlCommand("DELETE FROM Venta WHERE CodigoMedicamento=@c", con);
            cmdDelVentas.Parameters.AddWithValue("@c", codigo);
            cmdDelVentas.ExecuteNonQuery();

            var cmdDelLotes = new SqlCommand("DELETE FROM Lote WHERE CodigoMedicamento=@c", con);
            cmdDelLotes.Parameters.AddWithValue("@c", codigo);
            cmdDelLotes.ExecuteNonQuery();

            var cmd = new SqlCommand("DELETE FROM Medicamento WHERE Codigo=@c", con);
            cmd.Parameters.AddWithValue("@c", codigo);
            cmd.ExecuteNonQuery();
        }

        public Medicamento GetByCodigo(string codigo)
        {
            using var con = _cx.GetConnection();
            con.Open();

            var cmd = new SqlCommand("SELECT Codigo, NombreComercial, PrincipioActivo, Concentracion, RequiereReceta, Categoria, PrecioUnitario FROM Medicamento WHERE Codigo=@c", con);
            cmd.Parameters.AddWithValue("@c", codigo);

            using var reader = cmd.ExecuteReader();
            if (!reader.Read()) return null;

            var m = new Medicamento
            {
                Codigo = reader.GetString(0),
                NombreComercial = reader.IsDBNull(1) ? "" : reader.GetString(1),
                PrincipioActivo = reader.IsDBNull(2) ? "" : reader.GetString(2),
                Concentracion = reader.IsDBNull(3) ? "" : reader.GetString(3),
                RequiereReceta = reader.GetBoolean(4),
                Categoria = reader.IsDBNull(5) ? "" : reader.GetString(5),
                PrecioUnitario = reader.GetDecimal(6)
            };

            // cargar lotes
            var lr = new LoteRepository();
            m.Lotes = lr.GetByMedicamento(codigo);

            return m;
        }

        public List<Medicamento> ListAll()
        {
            var lista = new List<Medicamento>();
            using var con = _cx.GetConnection();
            con.Open();

            var cmd = new SqlCommand("SELECT Codigo, NombreComercial, PrincipioActivo, Concentracion, RequiereReceta, Categoria, PrecioUnitario FROM Medicamento ORDER BY NombreComercial", con);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                lista.Add(new Medicamento
                {
                    Codigo = reader.GetString(0),
                    NombreComercial = reader.IsDBNull(1) ? "" : reader.GetString(1),
                    PrincipioActivo = reader.IsDBNull(2) ? "" : reader.GetString(2),
                    Concentracion = reader.IsDBNull(3) ? "" : reader.GetString(3),
                    RequiereReceta = reader.GetBoolean(4),
                    Categoria = reader.IsDBNull(5) ? "" : reader.GetString(5),
                    PrecioUnitario = reader.GetDecimal(6)
                });
            }

            // Opcional: cargar stock (lotes) por cada uno si quieres (omito por rendimiento)
            return lista;
        }

        public List<Medicamento> BuscarPorPrincipioActivo(string termino)
        {
            var lista = new List<Medicamento>();
            using var con = _cx.GetConnection();
            con.Open();

            var cmd = new SqlCommand("SELECT Codigo, NombreComercial, PrincipioActivo, Concentracion, RequiereReceta, Categoria, PrecioUnitario FROM Medicamento WHERE PrincipioActivo LIKE @t ORDER BY NombreComercial", con);
            cmd.Parameters.AddWithValue("@t", "%" + termino + "%");

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                lista.Add(new Medicamento
                {
                    Codigo = reader.GetString(0),
                    NombreComercial = reader.IsDBNull(1) ? "" : reader.GetString(1),
                    PrincipioActivo = reader.IsDBNull(2) ? "" : reader.GetString(2),
                    Concentracion = reader.IsDBNull(3) ? "" : reader.GetString(3),
                    RequiereReceta = reader.GetBoolean(4),
                    Categoria = reader.IsDBNull(5) ? "" : reader.GetString(5),
                    PrecioUnitario = reader.GetDecimal(6)
                });
            }
            return lista;
        }
    }

    public class LoteRepository
    {
        private readonly Conexion _cx = new Conexion();

        public void Insert(Lote l)
        {
            using var con = _cx.GetConnection();
            con.Open();

            var cmd = new SqlCommand("INSERT INTO Lote (CodigoMedicamento, Cantidad, FechaVencimiento) VALUES (@codigo, @cant, @fecha)", con);
            cmd.Parameters.AddWithValue("@codigo", l.CodigoMedicamento);
            cmd.Parameters.AddWithValue("@cant", l.Cantidad);
            cmd.Parameters.AddWithValue("@fecha", l.FechaVencimiento);
            cmd.ExecuteNonQuery();
        }

        public List<Lote> GetByMedicamento(string codigo)
        {
            var lista = new List<Lote>();
            using var con = _cx.GetConnection();
            con.Open();

            var cmd = new SqlCommand("SELECT IdLote, CodigoMedicamento, Cantidad, FechaVencimiento FROM Lote WHERE CodigoMedicamento=@c ORDER BY FechaVencimiento", con);
            cmd.Parameters.AddWithValue("@c", codigo);

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                lista.Add(new Lote
                {
                    IdLote = reader.GetInt32(0),
                    CodigoMedicamento = reader.GetString(1),
                    Cantidad = reader.GetInt32(2),
                    FechaVencimiento = reader.GetDateTime(3)
                });
            }
            return lista;
        }
    }

    public class VentaRepository
    {
        private readonly Conexion _cx = new Conexion();

        public void RegistrarVenta(Venta v)
        {
            using var con = _cx.GetConnection();
            con.Open();

            var tx = con.BeginTransaction();
            try
            {
                var cmd = new SqlCommand("INSERT INTO Venta (CodigoMedicamento, Cantidad, PrecioUnitario) VALUES (@c, @cant, @precio); SELECT CAST(SCOPE_IDENTITY() AS INT);", con, tx);
                cmd.Parameters.AddWithValue("@c", v.CodigoMedicamento);
                cmd.Parameters.AddWithValue("@cant", v.Cantidad);
                cmd.Parameters.AddWithValue("@precio", v.PrecioUnitario);

                var id = (int)cmd.ExecuteScalar();
                // Aqui podrías disminuir stock en Lotes (FIFO) según tu lógica. Por simplicidad solo insertamos venta.
                tx.Commit();
            }
            catch
            {
                tx.Rollback();
                throw;
            }
        }

        public List<Venta> GetVentasBetween(DateTime desde, DateTime hasta)
        {
            var lista = new List<Venta>();
            using var con = _cx.GetConnection();
            con.Open();

            var cmd = new SqlCommand("SELECT IdVenta, CodigoMedicamento, Cantidad, PrecioUnitario, Fecha FROM Venta WHERE Fecha BETWEEN @d AND @h ORDER BY Fecha", con);
            cmd.Parameters.AddWithValue("@d", desde);
            cmd.Parameters.AddWithValue("@h", hasta);

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                lista.Add(new Venta
                {
                    IdVenta = reader.GetInt32(0),
                    CodigoMedicamento = reader.GetString(1),
                    Cantidad = reader.GetInt32(2),
                    PrecioUnitario = reader.GetDecimal(3),
                    Fecha = reader.GetDateTime(4)
                });
            }
            return lista;
        }
    }

    public class UsuarioRepository
    {
        private readonly Conexion _cx = new Conexion();

        public (string ClaveHash, string Rol) GetUsuario(string usuario)
        {
            using var con = _cx.GetConnection();
            con.Open();

            var cmd = new SqlCommand("SELECT ClaveHash, Rol FROM Usuario WHERE Usuario=@u", con);
            cmd.Parameters.AddWithValue("@u", usuario);

            using var reader = cmd.ExecuteReader();
            if (!reader.Read()) return (null, null);

            return (reader.IsDBNull(0) ? null : reader.GetString(0), reader.IsDBNull(1) ? null : reader.GetString(1));
        }
    }
}
