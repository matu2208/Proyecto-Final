using System;
using System.Collections.Generic;
using BibliotecaEntidades;
using BibliotecaDocumentos;

namespace ProyectoConsola
{
    class Program
    {
        // Listas globales
        static List<Producto> productos = new List<Producto>();
        static List<Cliente> clientes = new List<Cliente>();
        static List<Vendedor> vendedores = new List<Vendedor>();
        static List<Proveedor> proveedores = new List<Proveedor>();
        static List<Boleta> boletas = new List<Boleta>();

        static void Main(string[] args)
        {
            bool salir = false;
            while (!salir)
            {
                Console.Clear();
                Console.WriteLine("=== SISTEMA PARA GESTIONAR VENTAS ===");
                Console.WriteLine("1. REGISTRAR");
                Console.WriteLine("2. VENTAS");
                Console.WriteLine("3. REPORTES");
                Console.WriteLine("4. SALIR");
                Console.Write("Seleccione una opción: ");

                string opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1": MenuRegistrar(); break;
                    case "2": MenuVentas(); break;
                    case "3": MenuReportes(); break;
                    case "4": salir = true; break;
                    default: Console.WriteLine("Opción inválida."); break;
                }

                Console.WriteLine("\nPresione una tecla para continuar...");
                Console.ReadKey();
            }
        }

        // --- REGISTRAR ---
        static void MenuRegistrar()
        {
            Console.Clear();
            Console.WriteLine("=== REGISTRAR ===");
            Console.WriteLine("1. PRODUCTOS");
            Console.WriteLine("2. CLIENTES");
            Console.WriteLine("3. VENDEDORES");
            Console.WriteLine("4. PROVEEDORES");
            Console.Write("Seleccione una opción: ");
            string opcion = Console.ReadLine();

            switch (opcion)
            {
                case "1": RegistrarProducto(); break;
                case "2": RegistrarCliente(); break;
                case "3": RegistrarVendedor(); break;
                case "4": RegistrarProveedor(); break;
                default: Console.WriteLine("Opción inválida."); break;
            }
        }

        static void RegistrarProducto()
        {
            Console.Clear();
            Console.WriteLine("=== REGISTRAR PRODUCTO ===");
            Producto p = new Producto();
            Console.Write("Código: "); p.Codigo = Console.ReadLine();
            if (productos.Exists(x => x.Codigo == p.Codigo)) { Console.WriteLine("❌ Código ya existe."); return; }
            Console.Write("Nombre: "); p.Nombre = Console.ReadLine();
            if (productos.Exists(x => x.Nombre == p.Nombre)) { Console.WriteLine("❌ Nombre ya existe."); return; }
            Console.Write("Categoría: "); p.Categoria = Console.ReadLine();
            Console.Write("Stock: "); p.Stock = int.Parse(Console.ReadLine());
            Console.Write("Precio Unitario: "); p.PrecioUnitario = decimal.Parse(Console.ReadLine());
            productos.Add(p);
            Console.WriteLine("✅ Producto registrado.");
        }

        static void RegistrarCliente()
        {
            Console.Clear();
            Console.WriteLine("=== REGISTRAR CLIENTE ===");
            Cliente c = new Cliente();
            Console.Write("DNI: "); c.DNI = Console.ReadLine();
            if (clientes.Exists(x => x.DNI == c.DNI)) { Console.WriteLine("❌ DNI ya existe."); return; }
            Console.Write("Nombres: "); c.Nombres = Console.ReadLine();
            Console.Write("Apellidos: "); c.Apellidos = Console.ReadLine();
            Console.Write("Teléfono: "); c.Telefono = Console.ReadLine();
            Console.Write("Email: "); c.Email = Console.ReadLine();
            Console.Write("Dirección: "); c.Direccion = Console.ReadLine();
            clientes.Add(c);
            Console.WriteLine("✅ Cliente registrado.");
        }

        static void RegistrarVendedor()
        {
            Console.Clear();
            Console.WriteLine("=== REGISTRAR VENDEDOR ===");
            Vendedor v = new Vendedor();
            Console.Write("Código: "); v.Codigo = Console.ReadLine();
            if (vendedores.Exists(x => x.Codigo == v.Codigo)) { Console.WriteLine("❌ Código ya existe."); return; }
            Console.Write("Nombres: "); v.Nombres = Console.ReadLine();
            Console.Write("Apellidos: "); v.Apellidos = Console.ReadLine();
            Console.Write("Sueldo: "); v.Sueldo = decimal.Parse(Console.ReadLine());
            Console.Write("Teléfono: "); v.Telefono = Console.ReadLine();
            vendedores.Add(v);
            Console.WriteLine("✅ Vendedor registrado.");
        }

        static void RegistrarProveedor()
        {
            Console.Clear();
            Console.WriteLine("=== REGISTRAR PROVEEDOR ===");
            Proveedor pr = new Proveedor();
            Console.Write("Código: "); pr.Codigo = Console.ReadLine();
            if (proveedores.Exists(x => x.Codigo == pr.Codigo)) { Console.WriteLine("❌ Código ya existe."); return; }
            Console.Write("Empresa: "); pr.Empresa = Console.ReadLine();
            Console.Write("RUC: "); pr.RUC = Console.ReadLine();
            Console.Write("Representante: "); pr.Representante = Console.ReadLine();
            Console.Write("Teléfono: "); pr.Telefono = Console.ReadLine();
            Console.Write("Dirección: "); pr.Direccion = Console.ReadLine();
            Console.Write("Ciudad: "); pr.Ciudad = Console.ReadLine();
            proveedores.Add(pr);
            Console.WriteLine("✅ Proveedor registrado.");
        }

        // --- VENTAS (SOLO BOLETA) ---
        static void MenuVentas()
        {
            Console.Clear();
            Console.WriteLine("=== VENTAS ===");
            Console.WriteLine("1. BOLETA");
            Console.Write("Seleccione una opción: ");
            string opcion = Console.ReadLine();
            if (opcion == "1") RegistrarBoleta();
        }

        static void RegistrarBoleta()
        {
            Console.Clear();
            Console.WriteLine("=== REGISTRAR BOLETA ===");
            Boleta b = new Boleta();
            Console.Write("Número Boleta: ");
            b.NumeroBoleta = Console.ReadLine();

            Console.Write("DNI Cliente: ");
            string dni = Console.ReadLine();
            b.Cliente = clientes.Find(c => c.DNI == dni);
            if (b.Cliente == null) { Console.WriteLine("❌ Cliente no encontrado."); return; }

            Console.Write("Código Vendedor: ");
            string codVend = Console.ReadLine();
            b.Vendedor = vendedores.Find(v => v.Codigo == codVend);
            if (b.Vendedor == null) { Console.WriteLine("❌ Vendedor no encontrado."); return; }

            bool agregarMas = true;
            while (agregarMas)
            {
                Console.Write("Código Producto: ");
                string codProd = Console.ReadLine();
                Producto prod = productos.Find(p => p.Codigo == codProd);
                if (prod == null) { Console.WriteLine("❌ Producto no encontrado."); }
                else
                {
                    Console.Write("Cantidad: ");
                    int cantidad = int.Parse(Console.ReadLine());
                    if (cantidad > prod.Stock)
                    {
                        Console.WriteLine("❌ Stock insuficiente.");
                    }
                    else
                    {
                        b.Detalles.Add((prod, cantidad));
                        prod.Stock -= cantidad; // descontar stock
                        Console.WriteLine("✅ Producto agregado.");
                    }
                }

                Console.Write("¿Agregar otro producto? (s/n): ");
                agregarMas = Console.ReadLine().ToLower() == "s";
            }

            // Calcular total
            decimal total = 0;
            foreach (var d in b.Detalles)
            {
                total += d.producto.PrecioUnitario * d.cantidad;
            }
            b.Total = total;

            boletas.Add(b);
            Console.WriteLine($"✅ Boleta registrada. Total: {b.Total:C}");
        }
        static void MenuReportes()
        {
            Console.Clear();
            Console.WriteLine("=== REPORTES ===");
            Console.WriteLine("1. CLIENTES");
            Console.WriteLine("2. PRODUCTOS");
            Console.WriteLine("3. VENDEDORES");
            Console.WriteLine("4. PROVEEDORES");
            Console.WriteLine("5. BOLETAS");
            Console.Write("Seleccione una opción: ");
            string opcion = Console.ReadLine();

            switch (opcion)
            {
                case "1": ReporteClientes(); break;
                case "2": ReporteProductos(); break;
                case "3": ReporteVendedores(); break;
                case "4": ReporteProveedores(); break;
                case "5": ReporteBoletas(); break;
                default: Console.WriteLine("Opción inválida."); break;
            }
        }

        static void ReporteClientes()
        {
            Console.Clear();
            Console.WriteLine("=== REPORTE CLIENTES ===");
            foreach (var c in clientes)
            {
                Console.WriteLine($"{c.DNI} - {c.Nombres} {c.Apellidos} - {c.Telefono} - {c.Email}");
            }
        }

        static void ReporteProductos()
        {
            Console.Clear();
            Console.WriteLine("=== REPORTE PRODUCTOS ===");
            foreach (var p in productos)
            {
                Console.WriteLine($"{p.Codigo} - {p.Nombre} - {p.Categoria} - Stock:{p.Stock} - Precio:{p.PrecioUnitario:C}");
            }
        }

        static void ReporteVendedores()
        {
            Console.Clear();
            Console.WriteLine("=== REPORTE VENDEDORES ===");
            foreach (var v in vendedores)
            {
                Console.WriteLine($"{v.Codigo} - {v.Nombres} {v.Apellidos} - Sueldo:{v.Sueldo:C} - Tel:{v.Telefono}");
            }
        }

        static void ReporteProveedores()
        {
            Console.Clear();
            Console.WriteLine("=== REPORTE PROVEEDORES ===");
            foreach (var pr in proveedores)
            {
                Console.WriteLine($"{pr.Codigo} - {pr.Empresa} - RUC:{pr.RUC} - {pr.Representante} - {pr.Ciudad}");
            }
        }

        static void ReporteBoletas()
        {
            Console.Clear();
            Console.WriteLine("=== REPORTE BOLETAS ===");
            foreach (var b in boletas)
            {
                Console.WriteLine($"Boleta:{b.NumeroBoleta} - Cliente:{b.Cliente.Nombres} - Vendedor:{b.Vendedor.Nombres} - Total:{b.Total:C}");
                foreach (var d in b.Detalles)
                {
                    Console.WriteLine($"   {d.producto.Nombre} x{d.cantidad} = {(d.producto.PrecioUnitario * d.cantidad):C}");
                }
            }
        }
    }
}


