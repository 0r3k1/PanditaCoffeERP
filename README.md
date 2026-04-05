# ☕ Pandita Coffe ERP & POS

**Pandita Coffe ERP** es un sistema completo de Planificación de Recursos Empresariales (ERP) y Punto de Venta (POS) diseñado específicamente para cafeterías y restaurantes. 

Desarrollado 100% en C# (.NET) para ejecutarse en terminales nativas de Windows, este proyecto es la **aplicación insignia (Showcase)** del motor gráfico de consola [ZFormat Engine](https://github.com/0r3k1/ZFormat), demostrando que es posible crear interfaces de texto (TUI) complejas, fluidas y libres de parpadeos.

---

## 🚀 Características del Sistema

El sistema cubre el ciclo de vida completo de la operación de una cafetería, dividido en módulos especializados:

* 🔐 **Autenticación y Roles:** Sistema de login seguro. Acceso basado en roles (Administrador, Cajero, Cocina/Barista).
* 📊 **Dashboard en Tiempo Real:** Pantalla principal con estadísticas vivas (órdenes pendientes, inventario crítico, clientes en espera).
* 🛍️ **Punto de Venta (POS):** Interfaz de ventas ágil dividida en catálogo y ticket, optimizada para uso intensivo con teclado.
* 🍳 **Monitor de Cocina (KDS):** Gestión de estados de pedidos (`Pendiente` ➔ `En Preparación` ➔ `Servido`) con desglose de ingredientes.
* 💳 **Módulo de Caja y Facturación:** Emisión de tickets de cobro detallados y gestión de métodos de pago (Efectivo/Tarjeta).
* 📦 **Inventario y Directorio (CRUD):** Gestión completa de Productos, Clientes y Usuarios, con validación de reglas de negocio (ej. no eliminar productos con stock).
* 📈 **Reportes y Cierre de Caja:** Generación de gráficos ASCII de los productos más vendidos y **exportación automática a Excel (.csv)**.

---

## 🏗️ Arquitectura y Tecnologías

El proyecto fue construido bajo una arquitectura limpia en capas (N-Tier) para separar la interfaz gráfica de las reglas de negocio:

* **Lenguaje:** C# / .NET
* **Motor Gráfico:** ZFormat Engine V2.0 (Doble búfer, Layouts dinámicos, Eventos de teclado).
* **Base de Datos (ZStorage):** Persistencia de datos local utilizando archivos `.json` estructurados (`usuarios.json`, `productos.json`, `pedidos.json`, `clientes.json`). Implementa el patrón *Data Seeding* para generar registros por defecto.
* **Estructura de Capas:**
  * `/Models`: Entidades de negocio (Producto, Pedido, Cliente).
  * `/Data`: Operaciones de lectura y escritura en el disco.
  * `/Logic`: Reglas estrictas del negocio y validaciones.
  * `/Views`: Componentes visuales construidos con ZFormat.

---

## 🖼️ Galería del Sistema

### 1. Tablero Principal y Estadísticas
![Dashboard Principal](assets/dashboard.png)

### 2. Módulo de Ventas (Punto de Venta)
![Punto de Venta](assets/pos.png)

### 3. Alertas y Reglas de Negocio
![Cuadros de Diálogo](assets/modal.png)

### 4. Menú "Acerca De" y Motivación
![Vista con Scroll](assets/about.png)

---

## ⚙️ Cómo Ejecutar el Proyecto

1. Clona este repositorio:
   ```bash
   git clone [https://github.com/0r3k1/PanditaCoffeERP.git](https://github.com/0r3k1/PanditaCoffeERP.git)
   ```

2. Abre la solución en Visual Studio.

3. Asegúrate de tener referenciada la librería ZFormat.dll (Puedes descargarla desde aqui [ZFormar/Release](https://github.com/0r3k1/ZFormat/releases/tag/v2.0.0)).

4. Compila y ejecuta el proyecto.

5. Credenciales de acceso por defecto:

    Usuario: Zarita (o Cristobal)

    Contraseña: Pandita.3012 (o PanditaFeliz.1994)

---

♥️ Historia y Motivación

Este software fue construido de cero como un regalo y una herramienta de enseñanza. Mi motivación principal fue una pequeña y hermosa jovencita, estudiante de Ingeniería en Computación. A través de este código, busqué ayudarle a comprender la apasionante labor del programador, demostrando cómo la lógica, el diseño y la estructuración de datos pueden dar vida a un sistema completo que resuelve problemas del mundo real.

    "La programación no es solo escribir instrucciones para una máquina; es el arte de estructurar el pensamiento para hacer la vida de otros más fácil."

---

👨‍💻 Creador

Desarrollado con dedicación por Cristobal Rodas (Zarita Dev).
Si este proyecto te ha servido de inspiración o aprendizaje, ¡no dudes en darle una ⭐ al repositorio!

---

📜 Licencia

Distribuido bajo la Licencia MIT. Consulta el archivo LICENSE para más información.