// ============================================================
// NekoCafe.Web/admin/js/modulos/bitacora.js
// Auditoría de acciones del sistema (/api/bitacora - Solo Admin)
// ============================================================

(function () {
  let registrosCache = [];
  let contenedorActual = null;
  let filtros = { modulo: "", accion: "", desde: "", hasta: "" };

  function formatoFechaHora(iso) {
    if (!iso) return "—";
    const fecha = new Date(iso);
    if (Number.isNaN(fecha.getTime())) return String(iso);
    return fecha.toLocaleString("es-PA", {
      day: "2-digit",
      month: "short",
      year: "numeric",
      hour: "2-digit",
      minute: "2-digit",
    });
  }

  function badgeAccion(accion) {
    const a = String(accion || "").toUpperCase();
    if (a.includes("ELIMIN") || a.includes("DELETE") || a.includes("ANUL") || a.includes("CANCEL")) {
      return "badge--error";
    }
    if (a.includes("CREAR") || a.includes("POST") || a.includes("REGISTR") || a.includes("RECIB")) {
      return "badge--ok";
    }
    if (a.includes("ACTUALIZ") || a.includes("EDIT") || a.includes("PUT")) {
      return "badge--alerta";
    }
    return "badge--neutro";
  }

  function construirHtml() {
    const hayFiltros = Boolean(filtros.modulo || filtros.accion || filtros.desde || filtros.hasta);

    const filas = registrosCache
      .map(
        (b) => `
        <tr>
          <td style="white-space:nowrap">${adminUI.escapar(formatoFechaHora(b.fechaHora))}</td>
          <td><strong>${adminUI.escapar(b.usuarioNombre || "Sistema / Anónimo")}</strong></td>
          <td>
            <span class="badge ${badgeAccion(b.accion)}">
              ${adminUI.escapar(b.accion)}
            </span>
          </td>
          <td>${adminUI.escapar(b.modulo || "—")}</td>
          <td>${adminUI.escapar(b.detalle || "—")}</td>
        </tr>`
      )
      .join("");

    const contenidoTabla = registrosCache.length
      ? `
        <div class="tabla-wrap">
          <table class="tabla">
            <thead>
              <tr>
                <th>Fecha y hora</th>
                <th>Usuario</th>
                <th>Acción</th>
                <th>Módulo</th>
                <th>Detalle</th>
              </tr>
            </thead>
            <tbody>${filas}</tbody>
          </table>
        </div>`
      : `
        <div class="vacio">
          <span class="pata pata--rosa"></span>
          <h3>Sin registros en bitácora</h3>
          <p>No hay movimientos registrados para los filtros seleccionados.</p>
        </div>`;

    return `
      <div class="toolbar">
        <form id="formFiltrosBitacora" class="toolbar__filtros">
          <input
            type="search"
            id="filtroBitModulo"
            placeholder="Módulo (ej. Gatos, Auth...)"
            value="${adminUI.escapar(filtros.modulo)}"
          />
          <input
            type="search"
            id="filtroBitAccion"
            placeholder="Acción (ej. LOGIN, POST...)"
            value="${adminUI.escapar(filtros.accion)}"
          />
          <input
            type="date"
            id="filtroBitDesde"
            title="Desde"
            value="${adminUI.escapar(filtros.desde)}"
          />
          <input
            type="date"
            id="filtroBitHasta"
            title="Hasta"
            value="${adminUI.escapar(filtros.hasta)}"
          />
          <button type="submit" class="btn btn--borde btn--sm">Filtrar</button>
          ${
            hayFiltros
              ? `<button type="button" id="btnLimpiarBitacora" class="btn btn--borde btn--sm">Limpiar</button>`
              : ""
          }
        </form>

        <button type="button" id="btnRefrescarBitacora" class="btn btn--borde btn--sm">
          Actualizar
        </button>
      </div>

      ${contenidoTabla}
    `;
  }

  function enlazarEventos() {
    const form = contenedorActual.querySelector("#formFiltrosBitacora");

    form?.addEventListener("submit", async (e) => {
      e.preventDefault();
      const desde = contenedorActual.querySelector("#filtroBitDesde").value;
      const hasta = contenedorActual.querySelector("#filtroBitHasta").value;

      if (desde && hasta && desde > hasta) {
        adminUI.mostrarToast("La fecha 'Desde' no puede ser mayor que 'Hasta'.", "error");
        return;
      }

      filtros.modulo = contenedorActual.querySelector("#filtroBitModulo").value.trim();
      filtros.accion = contenedorActual.querySelector("#filtroBitAccion").value.trim();
      filtros.desde = desde;
      filtros.hasta = hasta;
      await cargarYRenderizar();
    });

    contenedorActual.querySelector("#btnLimpiarBitacora")?.addEventListener("click", async () => {
      filtros = { modulo: "", accion: "", desde: "", hasta: "" };
      await cargarYRenderizar();
    });

    contenedorActual.querySelector("#btnRefrescarBitacora")?.addEventListener("click", async () => {
      await cargarYRenderizar();
      adminUI.mostrarToast("Bitácora actualizada.", "ok");
    });
  }

  async function cargarYRenderizar() {
    const lista = await api.get("/bitacora", filtros);
    registrosCache = Array.isArray(lista) ? lista : [];
    contenedorActual.innerHTML = construirHtml();
    enlazarEventos();
  }

  async function renderBitacora(contenedor) {
    contenedorActual = contenedor;
    await cargarYRenderizar();
  }

  adminUI.registrarModulo("bitacora", {
    render: renderBitacora,
  });
})();