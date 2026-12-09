// ============================================================
// NekoCafe.Web/admin/js/modulos/adopciones.js
// Gestión de Adopciones (/api/adopciones)
// ============================================================

(function () {
  let adopcionesCache = [];
  let gatosDisponiblesCache = [];
  let clientesCache = [];
  let contenedorActual = null;
  let filtroTexto = "";

  function hoyLocal() {
    const d = new Date();
    const y = d.getFullYear();
    const m = String(d.getMonth() + 1).padStart(2, "0");
    const day = String(d.getDate()).padStart(2, "0");
    return `${y}-${m}-${day}`;
  }

  function filtrarAdopciones() {
    const q = filtroTexto.trim().toLowerCase();
    if (!q) return adopcionesCache;
    return adopcionesCache.filter((a) =>
      [a.gatoNombre, a.razaNombre, a.clienteNombre, a.clienteCedula, a.registradoPor]
        .some((v) => String(v || "").toLowerCase().includes(q))
    );
  }

  function construirHtml() {
    const lista = filtrarAdopciones();

    const filas = lista
      .map(
        (a) => `
        <tr>
          <td>
            <strong>${adminUI.escapar(a.gatoNombre)}</strong><br />
            <small class="sub">${adminUI.escapar(a.razaNombre)}</small>
          </td>
          <td>
            <strong>${adminUI.escapar(a.clienteNombre)}</strong><br />
            <small class="sub">${adminUI.escapar(a.clienteCedula)}</small>
          </td>
          <td>${adminUI.escapar(adminUI.formatoFecha(a.fecha))}</td>
          <td>${adminUI.escapar(a.registradoPor)}</td>
          <td>${adminUI.escapar(a.observaciones || "—")}</td>
          <td class="tabla__acciones">
            ${(a.observaciones || "").toUpperCase().startsWith("[ANULADA")
              ? `<span class="badge">Anulada</span>`
              : `<button type="button" class="btn btn--peligro btn--xs" data-anular="${a.idAdopcion}">
              Anular
            </button>`}
          </td>
        </tr>`
      )
      .join("");

    const contenidoTabla = lista.length
      ? `
        <div class="tabla-wrap">
          <table class="tabla">
            <thead>
              <tr>
                <th>Gato</th>
                <th>Adoptante</th>
                <th>Fecha</th>
                <th>Registrado por</th>
                <th>Observaciones</th>
                <th>Acciones</th>
              </tr>
            </thead>
            <tbody>${filas}</tbody>
          </table>
        </div>`
      : `
        <div class="vacio">
          <span class="pata pata--rosa"></span>
          <h3>Sin adopciones</h3>
          <p>No hay adopciones registradas que coincidan con el filtro.</p>
        </div>`;

    return `
      <div class="toolbar">
        <div class="toolbar__filtros">
          <input
            type="search"
            id="filtroAdopcionTexto"
            placeholder="Filtrar por gato, cliente o cédula..."
            value="${adminUI.escapar(filtroTexto)}"
          />
          <span class="badge badge--neutro">
            ${gatosDisponiblesCache.length} gatos disponibles
          </span>
        </div>

        <button type="button" id="btnNuevaAdopcion" class="btn btn--primario btn--sm">
          + Registrar adopción
        </button>
      </div>

      ${contenidoTabla}
    `;
  }

  function abrirModalAdopcion() {
    if (!gatosDisponiblesCache.length) {
      adminUI.mostrarToast("No hay gatos en estado Disponible para adoptar.", "error");
      return;
    }
    if (!clientesCache.length) {
      adminUI.mostrarToast("Primero registra al menos un cliente.", "error");
      return;
    }

    const opcionesGatos = gatosDisponiblesCache
      .map(
        (g) =>
          `<option value="${g.idGato}">${adminUI.escapar(g.nombre)} — ${adminUI.escapar(g.razaNombre)}</option>`
      )
      .join("");

    const opcionesClientes = clientesCache
      .map(
        (c) =>
          `<option value="${c.idCliente}">${adminUI.escapar(c.nombre)} (${adminUI.escapar(c.cedula)})</option>`
      )
      .join("");

    const html = `
      <form id="formAdopcion" class="form-grid">
        <div class="campo">
          <label for="adopGato">Gato disponible *</label>
          <select id="adopGato" required>
            <option value="">Seleccione un gato...</option>
            ${opcionesGatos}
          </select>
        </div>

        <div class="campo">
          <label for="adopCliente">Cliente adoptante *</label>
          <select id="adopCliente" required>
            <option value="">Seleccione un cliente...</option>
            ${opcionesClientes}
          </select>
        </div>

        <div class="campo">
          <label for="adopFecha">Fecha de adopción</label>
          <input type="date" id="adopFecha" value="${hoyLocal()}" />
        </div>

        <div class="campo">
          <label for="adopObs">Observaciones (opcional)</label>
          <textarea id="adopObs" rows="3" maxlength="250" placeholder="Seguimiento, notas de entrega..."></textarea>
        </div>

        <div class="modal__acciones">
          <button type="button" class="btn btn--borde" id="btnCancelarModalAdop">Cancelar</button>
          <button type="submit" class="btn btn--primario" id="btnGuardarAdop">Confirmar adopción</button>
        </div>
      </form>
    `;

    adminUI.abrirModal("Registrar adopción", html);

    document.getElementById("btnCancelarModalAdop")?.addEventListener("click", () => adminUI.cerrarModal());

    document.getElementById("formAdopcion")?.addEventListener("submit", async (e) => {
      e.preventDefault();
      const btn = document.getElementById("btnGuardarAdop");
      const fechaVal = document.getElementById("adopFecha").value;
      const obsVal = document.getElementById("adopObs").value.trim();

      const payload = {
        idGato: Number(document.getElementById("adopGato").value),
        idCliente: Number(document.getElementById("adopCliente").value),
        fecha: fechaVal || null,
        observaciones: obsVal || null,
      };

      btn.disabled = true;
      btn.textContent = "Registrando...";
      try {
        await api.post("/adopciones", payload);
        adminUI.mostrarToast("Adopción registrada. El gato pasó a estado Adoptado.", "ok");
        adminUI.cerrarModal();
        await cargarYRenderizar();
      } catch (err) {
        adminUI.mostrarToast(err.message, "error");
        btn.disabled = false;
        btn.textContent = "Confirmar adopción";
      }
    });
  }

  async function anularAdopcion(idAdopcion) {
    const adop = adopcionesCache.find((a) => a.idAdopcion === idAdopcion);
    const gato = adop ? adop.gatoNombre : `#${idAdopcion}`;
    if (!confirm(`¿Anular la adopción de "${gato}"? El gato volverá a estar Disponible.`)) return;

    try {
      await api.post(`/adopciones/${idAdopcion}/anular`, {});
      adminUI.mostrarToast("Adopción anulada. El gato volvió a Disponible.", "ok");
      await cargarYRenderizar();
    } catch (err) {
      adminUI.mostrarToast(err.message, "error");
    }
  }

  function enlazarEventos() {
    const inputFiltro = contenedorActual.querySelector("#filtroAdopcionTexto");
    inputFiltro?.addEventListener("input", (e) => {
      filtroTexto = e.target.value;
      contenedorActual.innerHTML = construirHtml();
      enlazarEventos();
      const nuevoInput = contenedorActual.querySelector("#filtroAdopcionTexto");
      if (nuevoInput) {
        nuevoInput.focus();
        nuevoInput.setSelectionRange(filtroTexto.length, filtroTexto.length);
      }
    });

    contenedorActual.querySelector("#btnNuevaAdopcion")?.addEventListener("click", abrirModalAdopcion);

    contenedorActual.querySelectorAll("[data-anular]").forEach((btn) => {
      btn.addEventListener("click", () => anularAdopcion(Number(btn.dataset.anular)));
    });
  }

  async function cargarYRenderizar() {
    const [adopciones, gatosDisponibles, clientes] = await Promise.all([
      api.get("/adopciones"),
      api.get("/gatos", { estado: "Disponible" }),
      api.get("/clientes"),
    ]);

    adopcionesCache = Array.isArray(adopciones) ? adopciones : [];
    gatosDisponiblesCache = Array.isArray(gatosDisponibles) ? gatosDisponibles : [];
    clientesCache = Array.isArray(clientes) ? clientes : [];

    contenedorActual.innerHTML = construirHtml();
    enlazarEventos();
  }

  async function renderAdopciones(contenedor) {
    contenedorActual = contenedor;
    await cargarYRenderizar();
  }

  adminUI.registrarModulo("adopciones", {
    render: renderAdopciones,
  });
})();