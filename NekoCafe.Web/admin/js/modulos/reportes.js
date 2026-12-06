// ============================================================
// NekoCafe.Web/admin/js/modulos/reportes.js
// Generación y descarga de los 5 reportes CSV (/api/reportes/{nombre})
// ============================================================

(function () {
  const CATALOGO_REPORTES = [
    {
      nombre: "adopciones",
      titulo: "Adopciones",
      descripcion: "Adopciones realizadas en un rango de fechas.",
      filtros: ["fechas"],
    },
    {
      nombre: "gatos",
      titulo: "Inventario de Gatos",
      descripcion: "Listado de gatos filtrado por estado y raza.",
      filtros: ["estadoGato", "raza"],
    },
    {
      nombre: "reservas",
      titulo: "Reservas",
      descripcion: "Reservas registradas por rango de fechas y estado.",
      filtros: ["fechas", "estadoReserva"],
    },
    {
      nombre: "inventario-bajo",
      titulo: "Inventario Bajo",
      descripcion: "Productos con stock crítico por debajo del mínimo.",
      filtros: [],
    },
    {
      nombre: "pedidos",
      titulo: "Pedidos de Restock",
      descripcion: "Historial de pedidos por fecha, proveedor y estado.",
      filtros: ["fechas", "estadoPedido", "proveedor"],
    },
  ];

  let razasCache = [];
  let reporteSeleccionado = "adopciones";
  let contenedorActual = null;

  function hoyLocal() {
    const d = new Date();
    const y = d.getFullYear();
    const m = String(d.getMonth() + 1).padStart(2, "0");
    const day = String(d.getDate()).padStart(2, "0");
    return `${y}-${m}-${day}`;
  }

  function obtenerConfig(nombre) {
    return CATALOGO_REPORTES.find((r) => r.nombre === nombre) || CATALOGO_REPORTES[0];
  }

  function construirFiltrosHtml(config) {
    const campos = [];

    if (config.filtros.includes("fechas")) {
      campos.push(`
        <div class="campo">
          <label for="repDesde">Desde (opcional)</label>
          <input type="date" id="repDesde" />
        </div>
        <div class="campo">
          <label for="repHasta">Hasta (opcional)</label>
          <input type="date" id="repHasta" value="${hoyLocal()}" />
        </div>
      `);
    }

    if (config.filtros.includes("estadoGato")) {
      campos.push(`
        <div class="campo">
          <label for="repEstado">Estado del gato (opcional)</label>
          <select id="repEstado">
            <option value="">Todos</option>
            <option value="Disponible">Disponible</option>
            <option value="Residente">Residente</option>
            <option value="Adoptado">Adoptado</option>
          </select>
        </div>
      `);
    }

    if (config.filtros.includes("raza")) {
      const opciones = razasCache
        .map((r) => `<option value="${r.idRaza}">${adminUI.escapar(r.nombre)}</option>`)
        .join("");

      campos.push(`
        <div class="campo">
          <label for="repRaza">Raza (opcional)</label>
          <select id="repRaza">
            <option value="">Todas las razas</option>
            ${opciones}
          </select>
        </div>
      `);
    }

    if (config.filtros.includes("estadoReserva")) {
      campos.push(`
        <div class="campo">
          <label for="repEstado">Estado de reserva (opcional)</label>
          <select id="repEstado">
            <option value="">Todos</option>
            <option value="Pendiente">Pendiente</option>
            <option value="Confirmada">Confirmada</option>
            <option value="Completada">Completada</option>
            <option value="Cancelada">Cancelada</option>
          </select>
        </div>
      `);
    }

    if (config.filtros.includes("estadoPedido")) {
      campos.push(`
        <div class="campo">
          <label for="repEstado">Estado del pedido (opcional)</label>
          <select id="repEstado">
            <option value="">Todos</option>
            <option value="Pendiente">Pendiente</option>
            <option value="Recibido">Recibido</option>
            <option value="Cancelado">Cancelado</option>
          </select>
        </div>
      `);
    }

    if (config.filtros.includes("proveedor")) {
      campos.push(`
        <div class="campo">
          <label for="repProveedor">Proveedor (opcional)</label>
          <input type="text" id="repProveedor" placeholder="Nombre del proveedor..." />
        </div>
      `);
    }

    if (!campos.length) {
      return `<p class="sub">Este reporte no requiere filtros adicionales: exporta todos los productos con stock bajo.</p>`;
    }

    return campos.join("");
  }

  function construirHtml() {
    const config = obtenerConfig(reporteSeleccionado);

    const opcionesReporte = CATALOGO_REPORTES.map(
      (r) =>
        `<option value="${r.nombre}" ${r.nombre === reporteSeleccionado ? "selected" : ""}>
          ${adminUI.escapar(r.titulo)}
        </option>`
    ).join("");

    const tarjetas = CATALOGO_REPORTES.map(
      (r) => `
      <article
        class="card"
        data-sel-reporte="${r.nombre}"
        style="cursor:pointer;${r.nombre === reporteSeleccionado ? "outline:2px solid var(--rosa-acento, #d96c8a);" : ""}"
      >
        <div class="kpi__label">${adminUI.escapar(r.titulo)}</div>
        <p class="sub" style="margin:.4rem 0 0">${adminUI.escapar(r.descripcion)}</p>
      </article>`
    ).join("");

    return `
      <section class="kpi-grid" style="margin-bottom:1.25rem">
        ${tarjetas}
      </section>

      <section class="card">
        <h3 style="margin-top:0">${adminUI.escapar(config.titulo)}</h3>
        <p class="sub">${adminUI.escapar(config.descripcion)}</p>

        <form id="formReporteCsv" class="form-grid" style="margin-top:1rem">
          <div class="campo">
            <label for="repTipo">Tipo de reporte</label>
            <select id="repTipo">${opcionesReporte}</select>
          </div>

          ${construirFiltrosHtml(config)}

          <div class="modal__acciones" style="justify-content:flex-start;margin-top:.5rem">
            <button type="submit" id="btnDescargarCsv" class="btn btn--primario">
              Descargar CSV
            </button>
          </div>
        </form>
      </section>
    `;
  }

  function enlazarEventos() {
    const selectTipo = contenedorActual.querySelector("#repTipo");
    selectTipo?.addEventListener("change", () => {
      reporteSeleccionado = selectTipo.value;
      contenedorActual.innerHTML = construirHtml();
      enlazarEventos();
    });

    contenedorActual.querySelectorAll("[data-sel-reporte]").forEach((card) => {
      card.addEventListener("click", () => {
        reporteSeleccionado = card.dataset.selReporte;
        contenedorActual.innerHTML = construirHtml();
        enlazarEventos();
      });
    });

    contenedorActual.querySelector("#formReporteCsv")?.addEventListener("submit", async (e) => {
      e.preventDefault();
      const btn = contenedorActual.querySelector("#btnDescargarCsv");

      const desde = contenedorActual.querySelector("#repDesde")?.value || "";
      const hasta = contenedorActual.querySelector("#repHasta")?.value || "";
      const estado = contenedorActual.querySelector("#repEstado")?.value || "";
      const idRaza = contenedorActual.querySelector("#repRaza")?.value || "";
      const proveedor = contenedorActual.querySelector("#repProveedor")?.value.trim() || "";

      if (desde && hasta && desde > hasta) {
        adminUI.mostrarToast("La fecha 'Desde' no puede ser mayor que 'Hasta'.", "error");
        return;
      }

      const params = {
        formato: "csv",
        desde,
        hasta,
        estado,
        idRaza,
        proveedor,
      };

      const nombreArchivo = `reporte_${reporteSeleccionado}_${hoyLocal()}.csv`;

      btn.disabled = true;
      btn.textContent = "Generando CSV...";
      try {
        await api.descargarCsv(`/reportes/${reporteSeleccionado}`, nombreArchivo, params);
        adminUI.mostrarToast(`Reporte "${nombreArchivo}" descargado.`, "ok");
      } catch (err) {
        adminUI.mostrarToast(err.message, "error");
      } finally {
        btn.disabled = false;
        btn.textContent = "Descargar CSV";
      }
    });
  }

  async function renderReportes(contenedor) {
    contenedorActual = contenedor;
    try {
      const razas = await api.get("/razas");
      razasCache = Array.isArray(razas) ? razas : [];
    } catch {
      razasCache = [];
    }

    contenedorActual.innerHTML = construirHtml();
    enlazarEventos();
  }

  adminUI.registrarModulo("reportes", {
    render: renderReportes,
  });
})();