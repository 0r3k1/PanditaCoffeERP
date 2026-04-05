using System;
using ZFormat.Core;
using ZFormat.Controls;
using ZFormat.Layouts;

namespace PanditaCoffe.Views {
    public class AcercaDeView:ZPanel {
        private ZApp _app;
        private DashboardView _dashboard;

        public AcercaDeView(ZApp app, DashboardView dashboard) {
            _app = app;
            _dashboard = dashboard;

            Dock = ZDockMode.Fill;
            BackgroundColor = ConsoleColor.Black;

            var scroll = new ZScrollView {
                Dock = ZDockMode.Fill,
                BackgroundColor = ConsoleColor.Black
            };

            int anchoTexto = 75;

            // --- ENCABEZADO ---
            scroll.AddChild(new ZLabel("≡ ACERCA DE PANDITA COFFE ERP ≡") { X = 2, Y = 1, ForegroundColor = ConsoleColor.White, BackgroundColor = ConsoleColor.Black });
            scroll.AddChild(new ZLabel("Versión 1.0.0 | Desarrollado con ZFormat Engine") { X = 2, Y = 2, ForegroundColor = ConsoleColor.Cyan, BackgroundColor = ConsoleColor.Black });
            scroll.AddChild(new ZLabel("Creador: Cristobal Rodas (Zarita Dev)") { X = 2, Y = 3, ForegroundColor = ConsoleColor.Gray, BackgroundColor = ConsoleColor.Black });

            scroll.AddChild(new ZLabel(new string('─', anchoTexto)) { X = 2, Y = 4, ForegroundColor = ConsoleColor.DarkCyan, BackgroundColor = ConsoleColor.Black });

            // --- MOTIVACIÓN ---
            scroll.AddChild(new ZLabel("♥ MOTIVACIÓN:") { X = 2, Y = 5, ForegroundColor = ConsoleColor.Magenta, BackgroundColor = ConsoleColor.Black });

            string textoMotivacion = "Mi motivación fue una pequeña y hermosa jovencita, amable, dedicada, generosa, hermosa, siempre dispuesta a ayudar a otros y servir a Dios con todo su corazón, inteligente y distraída, con hermosos vestidos que resaltan su bello rostro, una hermosa cascada de rebeldes e indomables colochos que brotan de su cabeza, y un corazón tan hermoso y puro, donde ya habitaban tantas personas que ya no pude encontrar espacio para entrar.\n\nAsí que me motivé a crear la biblioteca de clases ZFormat para poder ayudarle a comprender la apasionante labor de programador, principalmente porque ella estaba estudiando ingeniería en computación en su universidad, en la cual debido a sus muchos quehaceres le costaba un poco poder comprender todos estos temas a ella sola, y dediqué unas cuantas horas de mi tiempo a ayudarla a comprender esta labor.";
            scroll.AddChild(new ZLabel(textoMotivacion) { X = 4, Y = 7, Width = anchoTexto, ForegroundColor = ConsoleColor.White, BackgroundColor = ConsoleColor.Black });

            // --- AGRADECIMIENTOS ---
            scroll.AddChild(new ZLabel("⭐ AGRADECIMIENTOS:") { X = 2, Y = 19, ForegroundColor = ConsoleColor.Yellow, BackgroundColor = ConsoleColor.Black });

            string textoAgradecimiento = "Le agradezco especialmente a esta hermosa joven por haberme brindado un poco de alegría y darme de nuevo la motivación para seguir adelante y no rendirme con esta pasión/hobby que tengo por la programación y las computadoras.";
            scroll.AddChild(new ZLabel(textoAgradecimiento) { X = 4, Y = 20, Width = anchoTexto, ForegroundColor = ConsoleColor.White, BackgroundColor = ConsoleColor.Black });

            // --- LICENCIA ---
            scroll.AddChild(new ZLabel("📜 LICENCIA (MIT License):") { X = 2, Y = 25, ForegroundColor = ConsoleColor.Green, BackgroundColor = ConsoleColor.Black });

            string textoLicencia = "Se concede permiso de forma gratuita a cualquier persona que obtenga una copia de este software y sus archivos de documentación (ZFormat), para utilizarlo, copiarlo, modificarlo y fusionarlo con fines educativos y comerciales. El software se proporciona \"tal cual\", sin garantía de ningún tipo.";
            scroll.AddChild(new ZLabel(textoLicencia) { X = 4, Y = 26, Width = anchoTexto, ForegroundColor = ConsoleColor.Gray, BackgroundColor = ConsoleColor.Black });

            // Agregamos el Scroll a la vista y le damos foco
            AddChild(scroll);

            // 💡 CAPTURAMOS LAS TECLAS Y FORZAMOS EL REDIBUJADO
            _app.OnGlobalKeyPressed += (key) => {
                // Solo si estamos viendo la ventana de "Acerca de"
                if(!_dashboard.ContenedorPrincipal.Children.Contains(this))
                    return;

                if(key.Key == ConsoleKey.UpArrow) {
                    scroll.ScrollUp();
                    _dashboard.ContenedorPrincipal.UpdateLayout(); // Obligamos a pintar la pantalla
                } else if(key.Key == ConsoleKey.DownArrow) {
                    scroll.ScrollDown();
                    _dashboard.ContenedorPrincipal.UpdateLayout(); // Obligamos a pintar la pantalla
                }
            };
        }
    }
}