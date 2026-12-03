# NekoCafe — Proyecto Final Fullstack

Sistema integral para la gestión de un café de gatos (**NekoCafe**), compuesto por una **aplicación de escritorio (C# WinForms)** y un **sitio web (panel administrativo + sitio público)** que consumen una **única API REST en ASP.NET Core (.NET 10)**. La API es el único componente que se comunica directamente con **SQL Server** mediante **ADO.NET** y consultas parametrizadas.

* **Asignaturas:** Desarrollo de Software IV (8397) y Desarrollo de Software V (Proyecto Integrado)
* **Docentes:** Prof. Juan Antonio Zamora Arosemena y Prof. Chiru
* **Entrega y sustentación:** Jueves 10 de diciembre de 2026
* **Archivo a subir en Moodle (actividad «NOTA SEMESTRAL»):** `Proyecto_Final_Grupo#.zip`

---

## 1. Equipo y Roles

| Persona | Nombre | Rol Principal | Responsabilidad Técnica |
|---|---|---|---|
| 1 | Lionel | Líder de proyecto, Backend API y BD | `Database/NekoCafe.sql`, `NekoCafe.Api/` (.NET 10 + ADO.NET), JWT, roles, bitácora |
| 2 | Juan | Desarrollador App de Escritorio | `NekoCafe/` (C# WinForms), `ApiClient`, migración de formularios y reportes/alertas |
| 3 | Winston | Desarrollador Web (Panel Admin) | `NekoCafe.Web/admin/` y `NekoCafe.Web/js/api.js` |
| 4 | joseph | Desarrollador Web (Público) y Documentación | `NekoCafe.Web/publico/`, identidad visual, match público y coordinación de `Docs/` |

---

## 2. Arquitectura y Estructura del Repositorio

```text
NekoCafe/
├── Database/
│   └── NekoCafe.sql        # Script único reproducible (borra y recrea la BD) - Persona 1
├── NekoCafe.Api/           # ASP.NET Core Web API (.NET 10, ADO.NET) - Persona 1
├── NekoCafe/               # Aplicación de escritorio C# WinForms (HttpClient) - Persona 2
├── NekoCafe.Web/           # Frontend Web (DS V)
│   ├── admin/              # Panel administrativo (HTML, CSS, JS) - Persona 3
│   ├── publico/            # Sitio público del café y adopciones - Persona 4
│   └── js/
│       └── api.js          # Cliente fetch centralizado, token y manejo de errores - Persona 3
├── Docs/                   # Prototipo inicial, trabajo escrito, diapositivas/video - Todos (coordina Persona 4)
├── .gitignore              # Excluir .vs/, bin/, obj/ y archivos temporales
└── README.md
```

---

## 3. Reglas de Arquitectura y Desarrollo

1. **Cero acceso directo a BD desde los clientes:** WinForms (`NekoCafe/`) no debe tener `System.Data.SqlClient`, cadenas de conexión SQL ni clases `*BD.cs`. Todo pasa por HTTP/JSON hacia `NekoCafe.Api`.
2. **ADO.NET parametrizado en la API:** Todos los repositorios/servicios de `NekoCafe.Api/` usan `Microsoft.Data.SqlClient` con consultas parametrizadas y transacciones en operaciones críticas (adopciones y pedidos).
3. **Seguridad y auditoría centralizadas:** La autenticación (JWT), autorización por roles (`Admin` y `Empleado`) y el registro automático en `Bitacora` viven en la API, garantizando las mismas reglas para escritorio y web.
4. **Flujo de trabajo en Git:**
   * Cada integrante trabaja en su rama: `api`, `escritorio`, `web-admin`, `web-publico`.
   * Integrar a `main` al final de cada jornada y avisar al equipo.
   * No modificar rutas ni nombres de propiedades JSON sin acuerdo previo.
   * Todo cambio estructural o de datos iniciales va siempre en `Database/NekoCafe.sql`.

---

## 4. Tareas Detalladas por Integrante

### Persona 1 — API REST (.NET 10) y Base de Datos (SQL Server)
* **Base de datos (`Database/NekoCafe.sql`):**
  - [ ] Subir y mantener el script completo (drop/create de `NekoCafe`, tablas, llaves, datos semilla).
  - [ ] Agregar columnas de compatibilidad en `Gatos` para el **Match de adopción** (ej. nivel de energía, convivencia con niños/mascotas, experiencia requerida).
  - [ ] Asegurar tablas de `Usuarios`, `Bitacora` y estructuras para `Pedidos` / `DetallePedidos`.
* **Infraestructura API (`NekoCafe.Api/`):**
  - [ ] Configurar ASP.NET Core Web API en **.NET 10** con ADO.NET y consultas parametrizadas.
  - [ ] Implementar `/auth/login` con generación de token JWT (`token`, `nombre`, `rol`).
  - [ ] Configurar middleware/atributos de roles (`Admin`, `Empleado`), restringiendo los `DELETE` y módulos administrativos exclusivamente a `Admin`.
  - [ ] Registrar automáticamente en `Bitacora` los inicios de sesión y operaciones `POST`, `PUT`, `DELETE` (usuario, acción, módulo, fecha/hora, detalle).
  - [ ] Habilitar CORS para `NekoCafe.Web` y configurar el servido de archivos estáticos para imágenes de razas/gatos.
* **Endpoints de negocio:**
  - [ ] CRUD completo de **Gatos, Razas, Clientes, Reservas, Adopciones, Productos y Usuarios**.
  - [ ] **Adopciones transaccionales:** registrar adopción (cambia estado del gato a `Adoptado`) y anular adopción (revierte estado del gato a `Disponible`).
  - [ ] **Pedidos de restock:** crear pedido, recibir pedido (transacción que suma stock en `Productos`) y cancelar pedido.
  - [ ] **Rutas públicas:** catálogo de gatos disponibles, menú del café, registro de reservas públicas y cálculo de **Match de adopción** (`/publico/match`).
  - [ ] **5 Reportes exportables (CSV):** `adopciones`, `gatos`, `reservas`, `inventario-bajo` y `pedidos`.
  - [ ] **Alertas automáticas (`/alertas`):** stock `< 10`, reservas del día, pedidos pendientes `> 3` días y gatos disponibles `> 1` año.

### Persona 2 — App de Escritorio (C# WinForms)
* **Limpieza y correcciones previas:**
  - [ ] Agregar `.gitignore` y eliminar `.vs/`, `bin/` y `obj/` del repositorio.
  - [ ] Eliminar `System.Data.SqlClient`, `ConexionBD.cs`, `UsuarioBD.cs` y `BitacoraBD.cs` (mantener `Sesion.cs` añadiendo el token JWT).
  - [ ] Reemplazar la cadena de conexión en `App.config` por `ApiUrl` (`http://localhost:5080/api`).
  - [ ] Corregir en inventario la llamada a `CargarPedidos()` en el `Load`, permitir editar gatos con estado `Adoptado` y recargar la lista de gatos tras registrar/anular una adopción.
* **Infraestructura HTTP (`ApiClient` y servicios `*Api`):**
  - [ ] Crear `ApiClient` con una instancia única de `HttpClient`, cabecera `Authorization: Bearer <token>` y métodos genéricos `GetAsync<T>`, `PostAsync`, `PutAsync`, `DeleteAsync` (`System.Net.Http.Json`).
  - [ ] Centralizar el manejo de errores HTTP: `401` (sesión expirada → volver a `FrmLogin`), `403` (sin permisos → `MessageBox`), `400`/`409` (validación/duplicado) y error de red (`"No se pudo conectar con el servidor"`).
  - [ ] Crear DTOs alineados al JSON en `camelCase` y clases `*Api` (`GatoApi`, `ClienteApi`, `ReservaApi`, `AdopcionApi`, `ProductoApi`, `PedidoApi`, `UsuarioApi`, `BitacoraApi`, `ReporteApi`, `AlertaApi`).
  - [ ] Garantizar que todos los eventos de UI usen `async void` + `await`, bloques `try/catch`, `Cursors.WaitCursor` y bloqueo temporal de botones durante peticiones.
* **Formularios a migrar y crear:**
  - [ ] **Ajustes base:** `FrmLogin` (autenticación vía API) y `FrmPrincipal` (menú por rol, quitar bitácora local al cerrar sesión, habilitar accesos a Reportes y Alertas).
  - [ ] **7 CRUD principales:** `FrmGatos` (patrón base), `FrmClientes`, `FrmReservas`, `FrmAdopciones` (con botón de anular), `FrmInventario` (productos + recepción/cancelación de pedidos), `FrmUsuarios` (solo `Admin`) y `FrmBitacora` (solo lectura, solo `Admin`).
  - [ ] **3 módulos nuevos:**
    - `FrmReportes`: `cboReporte` (5 reportes), `dtpDesde`, `dtpHasta`, `btnGenerar`, `dgvReporte` y `btnExportar` con `SaveFileDialog` (CSV).
    - **Alertas:** `tmrAlertas` + indicador `lblAlertas` en `FrmPrincipal` que abre `FrmAlertas`.
    - **Funcionalidad específica:** vista/panel de **Match de Adopción** (o seguimiento de compatibilidad) integrado con la API.

### Persona 3 — Web: Panel Administrativo (`NekoCafe.Web/admin/`)
* [ ] Validar boceto de pantallas con el docente antes de programar.
* [ ] Implementar `NekoCafe.Web/js/api.js` con URL base, envío de `Bearer <token>` y manejo unificado de errores (`401`, `403`, `400/409`).
* [ ] Pantalla de Login, persistencia de sesión y cierre de sesión.
* [ ] Menú dinámico según el rol (`Admin` vs `Empleado`).
* [ ] Dashboard / Panel principal con resumen y contador/lista de alertas activas.
* [ ] Módulos CRUD completos: **Gatos (y Razas), Clientes, Reservas, Adopciones, Productos y Pedidos**.
* [ ] Pantalla de **Reportes** con filtros y descarga directa en `.csv`.
* [ ] Vista de **Bitácora** y gestión de **Usuarios** (visibles y accesibles solo para `Admin`).

### Persona 4 — Web: Sitio Público (`NekoCafe.Web/publico/`) y Coordinación Documental
* [ ] Validar boceto de pantallas con el docente antes de programar.
* [ ] Definir guía de estilo compartida (paleta de colores, tipografía, logo y diseño responsivo para móvil/escritorio).
* [ ] **Inicio:** presentación del café, horarios, ubicación y llamados a la acción (reservar / adoptar).
* [ ] **Galería de Gatos Disponibles:** consumo de `/publico/gatos` con filtro por raza y ficha de cada gato.
* [ ] **Menú del Café:** consumo de `/publico/menu` con productos y precios actualizados desde la misma BD.
* [ ] **Formulario de Reserva:** envío a `POST /publico/reservas` con validación de campos y confirmación visual.
* [ ] **Match de Adopción (Funcionalidad específica):** cuestionario interactivo para el visitante que envía respuestas a `POST /publico/match` y muestra los gatos más compatibles con su porcentaje/razón de afinidad.
* [ ] Consolidar el trabajo escrito y las diapositivas/video en `Docs/`.

---

## 5. Contrato de la API REST

* **URL Base:** `http://localhost:5080/api`
* **Formato:** JSON en `camelCase` (ej. `idGato`, `fechaIngreso`, `stockActual`).
* **Autenticación:** `Authorization: Bearer <token>` en todas las rutas privadas.

| Ruta | Métodos | Cuerpo / Parámetros clave | Acceso |
|---|---|---|---|
| `/auth/login` | `POST` | `{ usuario, password }` → `{ token, nombre, rol }` | Público |
| `/publico/gatos` | `GET` | Filtro opcional por `idRaza` (solo `Disponible`) | Público |
| `/publico/menu` | `GET` | Lista de productos públicos del café | Público |
| `/publico/reservas` | `POST` | `{ nombre, cedula, telefono, correo, fecha, hora, cantidadPersonas }` | Público |
| `/publico/match` | `POST` | `{ respuestas... }` → lista ordenada de gatos compatibles | Público |
| `/razas` | `GET`, `POST` | Gestión de razas | Admin, Empleado |
| `/gatos`, `/gatos/{id}` | `GET`, `POST`, `PUT`, `DELETE` | Filtros por estado/raza; `DELETE` solo Admin | Admin, Empleado |
| `/clientes`, `/clientes/{id}` | `GET`, `POST`, `PUT`, `DELETE` | Búsqueda por cédula/nombre; `DELETE` solo Admin | Admin, Empleado |
| `/reservas`, `/reservas/{id}` | `GET`, `POST`, `PUT`, `DELETE` | Filtros por fecha/estado; `DELETE` solo Admin | Admin, Empleado |
| `/adopciones`, `/adopciones/{id}` | `GET`, `POST`, `PUT`, `DELETE` | `POST` registra; `DELETE` o `/adopciones/{id}/anular` revierte | Admin, Empleado |
| `/productos`, `/productos/{id}` | `GET`, `POST`, `PUT`, `DELETE` | Inventario y menú; `DELETE` solo Admin | Admin, Empleado |
| `/pedidos`, `/pedidos/{id}` | `GET`, `POST` | Órdenes de reabastecimiento con detalle | Admin, Empleado |
| `/pedidos/{id}/recibir` | `POST` | Marca recibido y suma stock en transacción | Admin, Empleado |
| `/pedidos/{id}/cancelar` | `POST` | Cancela pedido pendiente | Admin, Empleado |
| `/usuarios`, `/usuarios/{id}` | `GET`, `POST`, `PUT`, `DELETE` | Administración de cuentas y roles | **Solo Admin** |
| `/bitacora` | `GET` | Filtros por fecha, usuario o módulo | **Solo Admin** |
| `/alertas` | `GET` | Alertas activas consolidadas | Admin, Empleado |
| `/reportes/{nombre}` | `GET` | Query `?desde=YYYY-MM-DD&hasta=YYYY-MM-DD&formato=csv` | Admin, Empleado |

### Detalle de los 5 Reportes Exportables (`{nombre}`)
1. `adopciones` — Adopciones realizadas en un rango de fechas.
2. `gatos` — Inventario de gatos agrupado/filtrado por estado y raza.
3. `reservas` — Reservas registradas en un rango de fechas.
4. `inventario-bajo` — Productos con stock crítico por debajo del mínimo.
5. `pedidos` — Historial de pedidos de reabastecimiento por proveedor y estado.

### Condiciones de Alertas Automáticas (`/alertas`)
1. **Stock bajo:** productos con existencias `< 10` unidades.
2. **Reservas del día:** visitas programadas para la fecha actual.
3. **Pedidos demorados:** pedidos en estado pendiente por más de `3` días.
4. **Adopción prolongada:** gatos en estado `Disponible` por más de `1` año.

---

## 6. Cronograma Hacia el Jueves 10 de Diciembre

| Día | Persona 1 (API y BD) | Persona 2 (WinForms) | Persona 3 (Web Admin) | Persona 4 (Web Público y Docs) |
|---|---|---|---|---|
| **Vie 4** | Proyecto .NET 10, BD, login, JWT y roles | Correcciones locales y limpieza de repo | Boceto (revisión docente) y login | Boceto (revisión docente) y guía visual |
| **Sáb 5** | CRUD base + bitácora automática | `ApiClient`, `Sesion` + token y `FrmLogin` | CRUD con datos/API base | Inicio, galería de gatos y menú |
| **Dom 6** | Adopciones, pedidos y rutas públicas | `FrmGatos`, `FrmClientes`, `FrmReservas` | Conectar CRUD admin a la API | Conectar galería, menú y reservas |
| **Lun 7** | 5 reportes CSV, alertas y `/publico/match` | `FrmAdopciones`, `FrmInventario`, `FrmUsuarios`, `FrmBitacora` | Panel de alertas y bitácora | Formulario/resultados de Match |
| **Mar 8** | Pruebas de integración, CORS e imágenes | `FrmReportes`, `FrmAlertas` y Match | Pantalla de reportes CSV | Adaptación móvil y consolidación `Docs/` |
| **Mié 9** | **Todo el equipo:** pruebas cruzadas (WinForms ↔ Web ↔ API), cierre del documento, diapositivas/video, armado de `Proyecto_Final_Grupo#.zip` y ensayo de sustentación | | | |
| **Jue 10** | **Entrega en Moodle y Sustentación Temática en Clase** | | | |

---

## 7. Checklist de Entregables y Sustentación

* [ ] **Prototipo inicial aprobado:** bocetos/wireframes revisados por el docente e incluidos en los anexos del documento.
* [ ] **Trabajo escrito formal (`Docs/`):**
  - [ ] Página de presentación, índice, introducción, contenido, recomendaciones, conclusiones y bibliografía.
  - [ ] Anexos con imágenes del prototipo inicial y explicación funcional de cada pantalla (WinForms + Web Admin + Web Público).
  - [ ] Experiencia individual detallada de cada uno de los 4 integrantes durante el desarrollo.
  - [ ] Justificación técnica de cualquier herramienta, librería o framework adicional a lo visto en clase (ej. `System.IdentityModel.Tokens.Jwt` para autenticación JWT, librerías de exportación o utilidades frontend).
* [ ] **Paquete comprimido `Proyecto_Final_Grupo#.zip` (subir a Moodle en «NOTA SEMESTRAL»):**
  - [ ] Código fuente completo de `NekoCafe/` (AppForms), `NekoCafe.Api/` (API REST) y `NekoCafe.Web/` (Sitio Web).
  - [ ] Script actualizado `Database/NekoCafe.sql`.
* [ ] **Presentación y sustentación en clase (Jueves 10 de diciembre):**
  - [ ] Diapositivas o video explicativo listo.
  - [ ] Ambientación / vestuario temático acorde a **NekoCafe**.
  - [ ] Demostración en vivo mostrando sincronización real entre AppForms y Sitio Web contra la misma API (login, roles, bitácora, CRUD, 5 reportes, alertas y Match de adopción).
  - [ ] Defensa técnica individual de cada integrante según su rol.