using System;
using System.Collections.Generic;
using System.Linq;
using ZFormat.Core;
using ZFormat.Controls;
using ZFormat.Layouts;
using ZFormat.Components;
using ZFormat.Utils;
using PanditaCoffe.Models;
using PanditaCoffe.Logic;

namespace PanditaCoffe.Views {
    public class ReportesView : ZPanel {
        private PedidoLogic _pedidoLogic = new PedidoLogic();
        private ZApp _app;
        private DashboardView _dashboard;

        public ReportesView(ZApp app, DashboardView dashboard) {
            _app = app;
            _dashboard = dashboard;
            
            Dock = ZDockMode.Fill;
            BackgroundColor = ConsoleColor.Black;

            ConstruirInterfaz();
        }

        private void ConstruirInterfaz() {
            AddChild(new ZLabel("≡ PANEL DE REPORTES Y CIERRE DE CAJA ≡") { X = 2, Y = 1, ForegroundColor = ConsoleColor.White, BackgroundColor = ConsoleColor.Black });

            // 1. OBTENER LOS DATOS REALES
            var todosLosPedidos = _pedidoLogic.ObtenerHistorialCompleto();
            var pedidosPagados = todosLosPedidos.Where(p => p.Estado == EstadoPedido.Pagado).ToList();

            double ingresosTotales = pedidosPagados.Sum(p => p.Total);
            int ventasEfectivo = pedidosPagados.Count(p => p.MetodoPago == "Efectivo");
            int ventasTarjeta = pedidosPagados.Count(p => p.MetodoPago == "Tarjeta");

            // --- PANEL IZQUIERDO: RESUMEN FINANCIERO ---
            var pnlFinanzas = new ZPanel { X = 2, Y = 3, Width = 35, Height = 14, BackgroundColor = ConsoleColor.DarkBlue };
            pnlFinanzas.AddChild(new ZLabel("💰 RESUMEN FINANCIERO") { X = 2, Y = 1, ForegroundColor = ConsoleColor.Yellow, BackgroundColor = ConsoleColor.DarkBlue });
            pnlFinanzas.AddChild(new ZLabel("───────────────────────────────") { X = 2, Y = 2, ForegroundColor = ConsoleColor.Gray, BackgroundColor = ConsoleColor.DarkBlue });

            pnlFinanzas.AddChild(new ZLabel("Órdenes Pagadas:") { X = 2, Y = 4, ForegroundColor = ConsoleColor.White, BackgroundColor = ConsoleColor.DarkBlue });
            pnlFinanzas.AddChild(new ZLabel(pedidosPagados.Count.ToString()) { X = 25, Y = 4, ForegroundColor = ConsoleColor.Cyan, BackgroundColor = ConsoleColor.DarkBlue });

            pnlFinanzas.AddChild(new ZLabel("Ingresos (Efectivo):") { X = 2, Y = 6, ForegroundColor = ConsoleColor.White, BackgroundColor = ConsoleColor.DarkBlue });
            pnlFinanzas.AddChild(new ZLabel(ventasEfectivo.ToString()) { X = 25, Y = 6, ForegroundColor = ConsoleColor.Green, BackgroundColor = ConsoleColor.DarkBlue });

            pnlFinanzas.AddChild(new ZLabel("Ingresos (Tarjeta):") { X = 2, Y = 7, ForegroundColor = ConsoleColor.White, BackgroundColor = ConsoleColor.DarkBlue });
            pnlFinanzas.AddChild(new ZLabel(ventasTarjeta.ToString()) { X = 25, Y = 7, ForegroundColor = ConsoleColor.Cyan, BackgroundColor = ConsoleColor.DarkBlue });

            pnlFinanzas.AddChild(new ZLabel("───────────────────────────────") { X = 2, Y = 9, ForegroundColor = ConsoleColor.Gray, BackgroundColor = ConsoleColor.DarkBlue });
            
            pnlFinanzas.AddChild(new ZLabel("TOTAL EN CAJA:") { X = 2, Y = 11, ForegroundColor = ConsoleColor.Yellow, BackgroundColor = ConsoleColor.DarkBlue });
            pnlFinanzas.AddChild(new ZLabel($"Q {ingresosTotales:0.00}") { X = 20, Y = 11, ForegroundColor = ConsoleColor.Green, BackgroundColor = ConsoleColor.DarkBlue });


            // --- PANEL DERECHO: TOP 3 PRODUCTOS (GRÁFICO ASCII) ---
            var pnlGrafico = new ZPanel { X = 40, Y = 3, Width = 50, Height = 14, BackgroundColor = ConsoleColor.DarkGray };
            pnlGrafico.AddChild(new ZLabel("⭐ TOP 3 PRODUCTOS MÁS VENDIDOS") { X = 2, Y = 1, ForegroundColor = ConsoleColor.Yellow, BackgroundColor = ConsoleColor.DarkGray });
            pnlGrafico.AddChild(new ZLabel("──────────────────────────────────────────────") { X = 2, Y = 2, ForegroundColor = ConsoleColor.Gray, BackgroundColor = ConsoleColor.DarkGray });

            // Lógica para agrupar todos los detalles de los pedidos pagados, sumar cantidades y sacar el Top 3
            var topProductos = pedidosPagados
                .SelectMany(p => p.Detalles)
                .GroupBy(d => d.NombreProducto)
                .Select(g => new { Nombre = g.Key, CantidadVendida = g.Sum(d => d.Cantidad) })
                .OrderByDescending(x => x.CantidadVendida)
                .Take(3)
                .ToList();

            if (topProductos.Count > 0) {
                int yPos = 4;
                int maxVentas = topProductos.First().CantidadVendida; // El más vendido será la barra del 100%

                foreach (var prod in topProductos) {
                    pnlGrafico.AddChild(new ZLabel($"{prod.Nombre} ({prod.CantidadVendida} unid.)") { X = 2, Y = yPos, ForegroundColor = ConsoleColor.White, BackgroundColor = ConsoleColor.DarkGray });
                    
                    // Matemáticas para el gráfico ASCII (Regla de 3)
                    int longitudBarra = (int)Math.Round((double)prod.CantidadVendida / maxVentas * 25);
                    string barraASCII = new string('█', Math.Max(1, longitudBarra)); // Al menos 1 bloque

                    pnlGrafico.AddChild(new ZLabel(barraASCII) { X = 2, Y = yPos + 1, ForegroundColor = ConsoleColor.Cyan, BackgroundColor = ConsoleColor.DarkGray });
                    yPos += 3;
                }
            } else {
                pnlGrafico.AddChild(new ZLabel("Aún no hay ventas registradas hoy.") { X = 5, Y = 6, ForegroundColor = ConsoleColor.Gray, BackgroundColor = ConsoleColor.DarkGray });
            }


            // --- BOTÓN DE EXPORTACIÓN EXCEL/CSV ---
            var btnExportar = new ZButton { Text = "[ EXPORTAR CIERRE DE CAJA A EXCEL (CSV) ]", X = 2, Y = 19, IsFocusable = true, BackgroundColor = ConsoleColor.Black, FocusColor = ConsoleColor.Green };
            
            btnExportar.OnClick += () => {
                GenerarReporteCSV(pedidosPagados);
            };

            AddChild(pnlFinanzas);
            AddChild(pnlGrafico);
            AddChild(btnExportar);

            _app.FocusedControl = btnExportar;
            btnExportar.HasFocus = true;
        }

        private void GenerarReporteCSV(List<Pedido> ventas) {
            if (ventas.Count == 0) {
                ZMessageBox.Show(new ZBuffer(Console.WindowWidth, Console.WindowHeight), "ERROR", "No hay ventas pagadas para exportar.");
                return;
            }

            string archivo = $"Cierre_Caja_{DateTime.Now:yyyyMMdd_HHmm}.csv";
            string[] encabezados = { "ID FACTURA", "CLIENTE", "HORA PAGO", "MÉTODO PAGO", "TOTAL" };
            
            List<string[]> filas = new List<string[]>();
            foreach (var v in ventas) {
                filas.Add(new[] { 
                    v.Id.ToString(), 
                    v.ClienteNombre, 
                    v.FechaPagado?.ToString("HH:mm:ss") ?? "", 
                    v.MetodoPago, 
                    v.Total.ToString("0.00") 
                });
            }

            try {
                // ¡AQUÍ USAMOS TU MAGNÍFICO ZSTORAGE!
                ZStorage.ExportToCSV(archivo, encabezados, filas);
                ZMessageBox.Show(new ZBuffer(Console.WindowWidth, Console.WindowHeight), "ÉXITO", $"Reporte generado correctamente:\n{archivo}", ConsoleColor.Green);
            } catch (Exception ex) {
                ZMessageBox.Show(new ZBuffer(Console.WindowWidth, Console.WindowHeight), "ERROR DE ARCHIVO", ex.Message);
            }
        }
    }
}