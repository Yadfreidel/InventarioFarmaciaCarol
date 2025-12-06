using System;
using System.Collections.Generic;
using System.Linq;

namespace FarmaciaCarol
{
    public enum Categoria
    {
        Analgesicos,
        Antibioticos,
        Antiinflamatorios,
        Antihipertensivos,
        Vitaminas,
        Antihistaminicos,
        Otros
    }

    public static class CategoriaExtensions
    {
        public static string NombreAmigable(this Categoria c) => c switch
        {
            Categoria.Analgesicos => "Analgésicos",
            Categoria.Antibioticos => "Antibióticos",
            Categoria.Antiinflamatorios => "Antiinflamatorios",
            Categoria.Antihipertensivos => "Antihipertensivos",
            Categoria.Vitaminas => "Vitaminas",
            Categoria.Antihistaminicos => "Antihistamínicos",
            _ => "Otros"
        };
    }

    public struct Dosis
    {
        public double Cantidad;
        public string Unidad;
        public Dosis(double cantidad, string unidad)
        {
            Cantidad = cantidad;
            Unidad = unidad;
        }
        public override string ToString() => $"{Cantidad} {Unidad}";
    }

    public class Lote
    {
        public int IdLote { get; set; }
        public string CodigoMedicamento { get; set; }
        public int Cantidad { get; set; }
        public DateTime FechaVencimiento { get; set; }
    }

    public class Medicamento
    {
        public string Codigo { get; set; }
        public string NombreComercial { get; set; }
        public string PrincipioActivo { get; set; }
        public string Concentracion { get; set; }
        public bool RequiereReceta { get; set; }
        public string Categoria { get; set; } // guardamos como texto para simplificar
        public decimal PrecioUnitario { get; set; }

        // Lotes se cargan por separado si deseas
        public List<Lote> Lotes { get; set; } = new List<Lote>();

        public int StockTotal => Lotes?.Sum(l => l.Cantidad) ?? 0;

        public override string ToString() =>
            $"{Codigo} - {NombreComercial} ({PrincipioActivo}) - {Concentracion} - Cat: {Categoria} - Stock: {StockTotal} - Precio: {PrecioUnitario:C}";
    }

    public class Venta
    {
        public int IdVenta { get; set; }
        public string CodigoMedicamento { get; set; }
        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
        public DateTime Fecha { get; set; }
    }
}
