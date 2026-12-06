// ============================================================
// NekoCafe.Web/admin/js/modulos/reservas.js
// CRUD de Reservas (/api/reservas)
// ============================================================

(function () {
  let reservasCache = [];
  let clientesCache = [];
  let contenedorActual = null;
  let filtros = { fecha: "", estado: "" };

  function hoyLocal() {
    const d = new Date();
    const y = d.getFullYear();
    const m = String(d.getMonth() + 1).padStart(2, "0");
    const day = String(d.getDate()).padStart(2, "0");
    return `${y}-${m}-${day}`;
  }

  function aInputFecha(valor) {
    return valor ? String(valor).slice(0, 10) : "";
  }

  function aInputHora(valor) {
    return valor ? String(valor).slice(0, 5) : "15:00";
  }

  function aHoraApi(valor) {
    const limpia = String(valor || "15:00").trim();
    return limpia.length === 5 ? `${limpia}:00` : limpia;
  }

  function mostrarHora(valor) {
    return valor ? String(valor).slice(0, 5) : "—";
  }

  function badgeEstado(estado) {
    switch (estado) {
      case "Confirmada":
      case "Completada":
        return "badge--ok";
      case "Pendiente":
        return "badge--alerta";
      case "Cancelada":
        return "badge--error";
      default:
        return "badge--neutro";
    }
  }

  function opcionesClientesHtml(seleccionado = "") {
    return clientesCache
      .map(
        (c) =>
          `<option value="${c.idCliente}" ${String(c.idCliente) === String(seleccionado) ? "selected" : ""}>
            ${adminUI.escapar(c.nombre)} (${adminUI.escapar(c.cedula)})
          </option>`
      )
      .join("");
  }

  function construirHtml() {
    const puedeEliminar = auth.esAdmin();

    const filas = reservasCache
      .map(
        (r) => `
        <tr>
          <td>
            <strong>${adminUI.escapar(r.clienteNombre)}</strong><br />
            <small class="sub">${adminUI.escapar(r.clienteCedula)}</small>
          </td>
          <td>${adminUI.escapar(adminUI.formatoFecha(r.fecha))}</td>
          <td>${adminUI.escapar(mostrarHora(r.hora))}</td>
          <td>${adminUI.escapar(r.cantidadPersonas)}</td>
          <td>
            <span class="badge ${badgeEstado(r.estado)}">
              ${adminUI.escapar(r.estado)}
            </span>
          </td>
          <td class="tabla__acciones">
            <button type="button" class="btn btn--borde btn--xs" data-editar="${r.idReserva}">
              Editar
            </button>
            ${
              puedeEliminar
                ? `<button type="button" class="btn btn--peligro btn--xs" data-eliminar="${r.idReserva}">
                    Eliminar
                  </button>`
                : ""
            }
          </td>
        </tr>`
      )
      .join("");

    const contenidoTabla = reservasCache.length
      ? `
        <div class="tabla-wrap">
          <table class="tabla">
            <thead>
              <tr>
                <th>Cliente</th>
                <th>Fecha</th>
                <th>Hora</th>
                <th>Personas</th>
                <th>Estado</th>
                <th>Acciones</th>
              </tr>
            </thead>
            <tbody>${filas}</tbody>
          </table>
        </div>`
      : `
        <div class="vacio">
          <span class="pata pata--rosa"></span>
          <h3>Sin reservas</h3>
          <p>No hay reservas registradas para los filtros seleccionados.</p>
        </div>`;

    return `
      <div class="toolbar">
        <form id="formFiltrosReservas" class="toolbar__filtros">
          <input
            type="date"
            id="filtroReservaFecha"
            value="${adminUI.escapar(filtros.fecha)}"
          />
          <select id="filtroReservaEstado">
            <option value="">Todos los estados</option>
            <option value="Pendiente" ${filtros.estado === "Pendiente" ? "selected" : ""}>Pendiente</option>
            <option value="Confirmada" ${filtros.estado === "Confirmada" ? "selected" : ""}>Confirmada</option>
            <option value="Completada" ${filtros.estado === "Completada" ? "selected" : ""}>Completada</option>
            <option value="Cancelada" ${filtros.estado === "Cancelada" ? "selected" : ""}>Cancelada</option>
          </select>
          <button type="submit" class="btn btn--borde btn--sm">Filtrar</button>
          ${
            filtros.fecha || filtros.estado
              ? `<button type="button" id="btnLimpiarFiltroReservas" class="btn btn--borde btn--sm">Limpiar</button>`
              : ""
          }
        </form>

        <button type="button" id="btnNuevaReserva" class="btn btn--primario btn--sm">
          + Nueva reserva
        </button>
      </div>

      ${contenidoTabla}
    `;
  }

  function abrirModalReserva(reserva = null) {
    if (!clientesCache.length) {
      adminUI.mostrarToast("Primero registra al menos un cliente para crear reservas.", "error");
      return;
    }

    const editando = Boolean(reserva);
    const titulo = editando ? `Editar reserva #${reserva.idReserva}` : "Nueva reserva";

    const html = `
      <form id="formReserva" class="form-grid">
        <div class="campo">
          <label for="reservaCliente">Cliente *</label>
          <select id="reservaCliente" required>
            <option value="">Seleccione un cliente...</option>
            ${opcionesClientesHtml(reserva?.idCliente || "")}
          </select>
        </div>

        <div class="campo">
          <label for="reservaFecha">Fecha *</label>
          <input type="date" id="reservaFecha" required value="${aInputFecha(reserva?.fecha) || hoyLocal()}" />
        </div>

        <div class="campo">
          <label for="reservaHora">Hora *</label>
          <input type="time" id="reservaHora" required value="${aInputHora(reserva?.hora)}" />
        </div>

        <div class="campo">
          <label for="reservaPersonas">Cantidad de personas (1 - 20) *</label>
          <input
            type="number"
            id="reservaPersonas"
            min="1"
            max="20"
            required
            value="${reserva?.cantidadPersonas ?? 2}"
          />
        </div>

        <div class="campo">
          <label for="reservaEstado">Estado *</label>
          <select id="reservaEstado" required>
            <option value="Pendiente" ${(reserva?.estado || "Pendiente") === "Pendiente" ? "selected" : ""}>Pendiente</option>
            <option value="Confirmada" ${reserva?.estado === "Confirmada" ? "selected" : ""}>Confirmada</option>
            <option value="Completada" ${reserva?.estado === "Completada" ? "selected" : ""}>Completada</option>
            <option value="Cancelada" ${reserva?.estado === "Cancelada" ? "selected" : ""}>Cancelada</option>
          </select>
        </div>

        <div class="modal__acciones">
          <button type="button" class="btn btn--borde" id="btnCancelarModalReserva">Cancelar</button>
          <button type="submit" class="btn btn--primario" id="btnGuardarReserva">
            ${editando ? "Guardar cambios" : "Registrar reserva"}
          </button>
        </div>
      </form>
    `;

    adminUI.abrirModal(titulo, html);

    document.getElementById("btnCancelarModalReserva")?.addEventListener("click", () => adminUI.cerrarModal());

    document.getElementById("formReserva")?.addEventListener("submit", async (e) => {
      e.preventDefault();
      const btn = document.getElementById("btnGuardarReserva");

      const payload = {
        idCliente: Number(document.getElementById("reservaCliente").value),
        fecha: document.getElementById("reservaFecha").value,
        hora: aHoraApi(document.getElementById("reservaHora").value),
        cantidadPersonas: Number(document.getElementById("reservaPersonas").value),
        estado: document.getElementById("reservaEstado").value,
      };

      btn.disabled = true;
      btn.textContent = "Guardando...";
      try {
        if (editando) {
          await api.put(`/reservas/${reserva.idReserva}`, payload);
          adminUI.mostrarToast("Reserva actualizada correctamente.", "ok");
        } else {
          await api.post("/reservas", payload);
          adminUI.mostrarToast("Reserva registrada correctamente.", "ok");
        }
        adminUI.cerrarModal();
        await cargarYRenderizar();
      } catch (err) {
        adminUI.mostrarToast(err.message, "error");
        btn.disabled = false;
        btn.textContent = editando ? "Guardar cambios" : "Registrar reserva";
      }
    });
  }

  async function eliminarReserva(idReserva) {
    if (!confirm(`¿Seguro que deseas eliminar la reserva #${idReserva}?`)) return;

    try {
      await api.delete(`/reservas/${idReserva}`);
      adminUI.mostrarToast("Reserva eliminada.", "ok");
      await cargarYRenderizar();
    } catch (err) {
      adminUI.mostrarToast(err.message, "error");
    }
  }

  function enlazarEventos() {
    const formFiltros = contenedorActual.querySelector("#formFiltrosReservas");
    const inputFecha = contenedorActual.querySelector("#filtroReservaFecha");
    const selectEstado = contenedorActual.querySelector("#filtroReservaEstado");

    const aplicarFiltros = async (e) => {
      if (e) e.preventDefault();
      filtros.fecha = inputFecha.value;
      filtros.estado = selectEstado.value;
      await cargarYRenderizar();
    };

    formFiltros?.addEventListener("submit", aplicarFiltros);
    inputFecha?.addEventListener("change", aplicarFiltros);
    selectEstado?.addEventListener("change", aplicarFiltros);

    contenedorActual.querySelector("#btnLimpiarFiltroReservas")?.addEventListener("click", async () => {
      filtros = { fecha: "", estado: "" };
      await cargarYRenderizar();
    });

    contenedorActual.querySelector("#btnNuevaReserva")?.addEventListener("click", () => abrirModalReserva(null));

    contenedorActual.querySelectorAll("[data-editar]").forEach((btn) => {
      btn.addEventListener("click", () => {
        const id = Number(btn.dataset.editar);
        const reserva = reservasCache.find((r) => r.idReserva === id);
        if (reserva) abrirModalReserva(reserva);
      });
    });

    contenedorActual.querySelectorAll("[data-eliminar]").forEach((btn) => {
      btn.addEventListener("click", () => eliminarReserva(Number(btn.dataset.eliminar)));
    });
  }

  async function cargarYRenderizar(recargarClientes = false) {
    if (recargarClientes || !clientesCache.length) {
      const [clientes, reservas] = await Promise.all([
        api.get("/clientes"),
        api.get("/reservas", filtros),
      ]);
      clientesCache = Array.isArray(clientes) ? clientes : [];
      reservasCache = Array.isArray(reservas) ? reservas : [];
    } else {
      const reservas = await api.get("/reservas", filtros);
      reservasCache = Array.isArray(reservas) ? reservas : [];
    }

    contenedorActual.innerHTML = construirHtml();
    enlazarEventos();
  }

  async function renderReservas(contenedor) {
    contenedorActual = contenedor;
    await cargarYRenderizar(true);
  }

  adminUI.registrarModulo("reservas", {
    render: renderReservas,
  });
})();