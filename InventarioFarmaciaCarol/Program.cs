using System;
using System.Globalization;

namespace FarmaciaCarol
{
    class Program
    {
        static MedicamentoRepository medRepo = new MedicamentoRepository();
        static LoteRepository loteRepo = new LoteRepository();
        static VentaRepository ventaRepo = new VentaRepository();

        static void Main()
        {
            if (!LoginService.IniciarSesion(out var rol))
            {
                Console.WriteLine("Saliendo...");
                return;
            }

            bool salir = false;
            while (!salir)
            {
                MostrarMenuPrincipal();
                Console.Write("Seleccione opción: ");
                var op = Console.ReadLine()?.Trim();

                try
                {
                    switch (op)
                    {
                        case "1": MenuMedicamentos(); break;
                        case "2": MenuLotes(); break;
                        case "3": RegistrarVenta(); break;
                        case "4": Reportes(); break;
                        case "5": ConsultasRapidas(); break;
                        case "6": MenuUsuarios(); break;
                        case "7": MenuConfiguracion(); break;
                        case "8": salir = true; break;

                        default:
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("Opción no válida.");
                            Console.ResetColor();
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"ERROR: {ex.Message}");
                    Console.ResetColor();
                }

                if (!salir)
                {
                    Console.WriteLine("\nPresione Enter para continuar...");
                    Console.ReadLine();
                }
            }

            Console.WriteLine("Saliendo...");
        }

        // ================================
        // MENU PRINCIPAL PROFESIONAL
        // ================================
        static void MostrarMenuPrincipal()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;

            Console.WriteLine("╔═══════════════════════════════════════════╗");
            Console.WriteLine("║         SISTEMA DE INVENTARIO —          ║");
            Console.WriteLine("║              FARMACIA CAROL              ║");
            Console.WriteLine("╚═══════════════════════════════════════════╝");

            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.Green;

            Console.WriteLine(" 1. Medicamentos (CRUD)");
            Console.WriteLine(" 2. Lotes (Agregar / Consultar)");
            Console.WriteLine(" 3. Registrar Venta");
            Console.WriteLine(" 4. Reportes");
            Console.WriteLine(" 5. Consultas rápidas");
            Console.WriteLine(" 6. Gestión de Usuarios");
            Console.WriteLine(" 7. Configuración del sistema");
            Console.WriteLine(" 8. Salir");
            Console.ResetColor();

            Console.WriteLine();
        }

        // ================================
        // MEDICAMENTOS CRUD
        // ================================
        static void MenuMedicamentos()
        {
            Console.Clear();
            Console.WriteLine("=== MEDICAMENTOS ===");
            Console.WriteLine("1. Listar todos");
            Console.WriteLine("2. Buscar por código");
            Console.WriteLine("3. Agregar nuevo");
            Console.WriteLine("4. Actualizar");
            Console.WriteLine("5. Eliminar");
            Console.WriteLine("6. Buscar por principio activo");
            Console.WriteLine("7. Volver");
            Console.Write("Opción: ");
            var o = Console.ReadLine()?.Trim();

            switch (o)
            {
                case "1": ListarMedicamentos(); break;
                case "2": BuscarPorCodigo(); break;
                case "3": AgregarMedicamento(); break;
                case "4": ActualizarMedicamento(); break;
                case "5": EliminarMedicamento(); break;
                case "6": BuscarPorPrincipioActivo(); break;
                default: break;
            }
        }

        static void ListarMedicamentos()
        {
            var lista = medRepo.ListAll();
            Console.WriteLine("=== LISTA DE MEDICAMENTOS ===");
            foreach (var m in lista) Console.WriteLine(m);
        }

        static void BuscarPorCodigo()
        {
            Console.Write("Código: ");
            var c = Console.ReadLine();
            var m = medRepo.GetByCodigo(c);
            if (m == null) { Console.WriteLine("No encontrado."); return; }

            Console.WriteLine(m);

            if (m.Lotes != null && m.Lotes.Count > 0)
            {
                Console.WriteLine("Lotes:");
                foreach (var l in m.Lotes)
                    Console.WriteLine($"  Id:{l.IdLote} Cant:{l.Cantidad} Vence:{l.FechaVencimiento:yyyy-MM-dd}");
            }
        }

        static void AgregarMedicamento()
        {
            Console.Write("Código: "); string codigo = Console.ReadLine();
            Console.Write("Nombre comercial: "); string nombre = Console.ReadLine();
            Console.Write("Principio activo: "); string principio = Console.ReadLine();
            Console.Write("Concentración: "); string conc = Console.ReadLine();
            Console.Write("Requiere receta (s/n): "); bool receta = Console.ReadLine().ToLower().StartsWith("s");
            Console.Write("Categoría: "); string cat = Console.ReadLine();
            Console.Write("Precio unitario: "); decimal precio = decimal.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

            var m = new Medicamento
            {
                Codigo = codigo,
                NombreComercial = nombre,
                PrincipioActivo = principio,
                Concentracion = conc,
                RequiereReceta = receta,
                Categoria = cat,
                PrecioUnitario = precio
            };

            medRepo.Insert(m);
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Medicamento agregado.");
            Console.ResetColor();
        }

        static void ActualizarMedicamento()
        {
            Console.Write("Código a actualizar: "); string codigo = Console.ReadLine();
            var m = medRepo.GetByCodigo(codigo);
            if (m == null) { Console.WriteLine("No encontrado."); return; }

            Console.Write($"Nombre ({m.NombreComercial}): ");
            string nombre = Console.ReadLine();
            if (!string.IsNullOrEmpty(nombre)) m.NombreComercial = nombre;

            Console.Write($"Principio ({m.PrincipioActivo}): ");
            string prin = Console.ReadLine();
            if (!string.IsNullOrEmpty(prin)) m.PrincipioActivo = prin;

            Console.Write($"Concentración ({m.Concentracion}): ");
            string conc = Console.ReadLine();
            if (!string.IsNullOrEmpty(conc)) m.Concentracion = conc;

            Console.Write($"Requiere receta (s/n) ({(m.RequiereReceta ? "s" : "n")}): ");
            string rec = Console.ReadLine();
            if (!string.IsNullOrEmpty(rec)) m.RequiereReceta = rec.ToLower().StartsWith("s");

            Console.Write($"Categoría ({m.Categoria}): ");
            string cat = Console.ReadLine();
            if (!string.IsNullOrEmpty(cat)) m.Categoria = cat;

            Console.Write($"Precio ({m.PrecioUnitario}): ");
            string pr = Console.ReadLine();
            if (!string.IsNullOrEmpty(pr)) m.PrecioUnitario = decimal.Parse(pr, CultureInfo.InvariantCulture);

            medRepo.Update(m);

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Actualizado.");
            Console.ResetColor();
        }

        static void EliminarMedicamento()
        {
            Console.Write("Código a eliminar: ");
            string c = Console.ReadLine();

            medRepo.Delete(c);
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Eliminado (si existía).");
            Console.ResetColor();
        }

        static void BuscarPorPrincipioActivo()
        {
            Console.Write("Principio activo: ");
            var t = Console.ReadLine();
            var lista = medRepo.BuscarPorPrincipioActivo(t);

            foreach (var m in lista)
                Console.WriteLine(m);
        }

        // ================================
        // LOTES
        // ================================
        static void MenuLotes()
        {
            Console.Clear();
            Console.WriteLine("=== LOTES ===");
            Console.WriteLine("1. Agregar lote");
            Console.WriteLine("2. Listar lotes por medicamento");
            Console.WriteLine("3. Volver");
            Console.Write("Opción: ");
            var o = Console.ReadLine()?.Trim();

            switch (o)
            {
                case "1": AgregarLote(); break;
                case "2": ListarLotesPorMed(); break;
                default: break;
            }
        }

        static void AgregarLote()
        {
            Console.Write("Código medicamento: "); string codigo = Console.ReadLine();
            Console.Write("Cantidad: "); int cant = int.Parse(Console.ReadLine());
            Console.Write("Fecha vencimiento (yyyy-mm-dd): "); DateTime fecha = DateTime.Parse(Console.ReadLine());

            var l = new Lote { CodigoMedicamento = codigo, Cantidad = cant, FechaVencimiento = fecha };
            loteRepo.Insert(l);

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Lote agregado.");
            Console.ResetColor();
        }

        static void ListarLotesPorMed()
        {
            Console.Write("Código medicamento: "); string codigo = Console.ReadLine();
            var lista = loteRepo.GetByMedicamento(codigo);

            if (lista.Count == 0)
            {
                Console.WriteLine("No hay lotes.");
                return;
            }

            foreach (var l in lista)
                Console.WriteLine($"Id:{l.IdLote} Cant:{l.Cantidad} Vence:{l.FechaVencimiento:yyyy-MM-dd}");
        }

        // ================================
        // REGISTRAR VENTA
        // ================================
        static void RegistrarVenta()
        {
            Console.Write("Código medicamento: "); string codigo = Console.ReadLine();
            Console.Write("Cantidad: "); int cant = int.Parse(Console.ReadLine());
            Console.Write("Precio unitario: "); decimal precio = decimal.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

            var v = new Venta { CodigoMedicamento = codigo, Cantidad = cant, PrecioUnitario = precio };
            ventaRepo.RegistrarVenta(v);

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Venta registrada.");
            Console.ResetColor();
        }

        // ================================
        // REPORTES
        // ================================
        static void Reportes()
        {
            Console.Clear();
            Console.WriteLine("=== REPORTES ===");
            Console.WriteLine("1. Ventas por rango de fechas");
            Console.WriteLine("2. Medicamentos con stock bajo");
            Console.WriteLine("3. Volver");
            Console.Write("Opción: ");
            var o = Console.ReadLine()?.Trim();

            switch (o)
            {
                case "1": ReporteVentas(); break;
                case "2": ReporteStockBajo(); break;
                default: break;
            }
        }

        static void ReporteVentas()
        {
            Console.Write("Desde (yyyy-mm-dd): "); DateTime d1 = DateTime.Parse(Console.ReadLine());
            Console.Write("Hasta (yyyy-mm-dd): "); DateTime d2 = DateTime.Parse(Console.ReadLine());

            var ventas = ventaRepo.GetVentasBetween(d1, d2);

            Console.WriteLine("Id | Codigo | Cant | Precio | Fecha");
            foreach (var v in ventas)
                Console.WriteLine($"{v.IdVenta} | {v.CodigoMedicamento} | {v.Cantidad} | {v.PrecioUnitario:C} | {v.Fecha:yyyy-MM-dd}");
        }

        static void ReporteStockBajo()
        {
            Console.Write("Umbral de stock: "); int u = int.Parse(Console.ReadLine());
            var meds = medRepo.ListAll();

            Console.WriteLine("Medicamento | StockTotal");
            foreach (var m in meds)
            {
                var mlotes = loteRepo.GetByMedicamento(m.Codigo);
                int stock = 0;
                foreach (var l in mlotes) stock += l.Cantidad;

                if (stock < u)
                    Console.WriteLine($"{m.NombreComercial} ({m.Codigo}) | {stock}");
            }
        }

        // ================================
        // CONSULTAS RÁPIDAS (VACÍO POR AHORA)
        // ================================
        static void ConsultasRapidas()
        {
            Console.Clear();
            Console.WriteLine("=== CONSULTAS RÁPIDAS ===");
            Console.WriteLine("1. Medicamentos próximos a vencer");
            Console.WriteLine("2. Buscar por categoría");
            Console.WriteLine("3. Top 10 más vendidos");
            Console.WriteLine("4. Volver");
            Console.Write("Opción: ");

            Console.ReadLine(); // Lógica se agregará luego
        }

        // ================================
        // GESTIÓN DE USUARIOS (VACÍO)
        // ================================
        static void MenuUsuarios()
        {
            Console.Clear();
            Console.WriteLine("=== GESTIÓN DE USUARIOS ===");
            Console.WriteLine("1. Crear usuario");
            Console.WriteLine("2. Cambiar contraseña");
            Console.WriteLine("3. Cambiar rol");
            Console.WriteLine("4. Eliminar usuario");
            Console.WriteLine("5. Volver");
            Console.Write("Opción: ");

            Console.ReadLine(); // Lógica futura
        }

        // ================================
        // CONFIGURACIÓN DEL SISTEMA (VACÍO)
        // ================================
        static void MenuConfiguracion()
        {
            Console.Clear();
            Console.WriteLine("=== CONFIGURACIÓN DEL SISTEMA ===");
            Console.WriteLine("1. Cambiar colores");
            Console.WriteLine("2. Respaldar base de datos");
            Console.WriteLine("3. Estadísticas generales");
            Console.WriteLine("4. Volver");
            Console.Write("Opción: ");

            Console.ReadLine(); // Lógica futura
        }
    }
}
