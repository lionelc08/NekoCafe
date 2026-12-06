// ============================================================
// NekoCafe.Web/admin/js/modulos/clientes.js
// CRUD de Clientes (/api/clientes)
// ============================================================

(function () {
  let clientesCache = [];
  let contenedorActual = null;
  let filtroBuscar = "";

  function construirHtml() {
    const puedeEliminar = auth.esAdmin();

    const filas = clientesCache
      .map(
        (c) => `
        <tr>
          <td><strong>${adminUI.escapar(c.nombre)}</strong></td>
          <td>${adminUI.escapar(c.cedula)}</td>
          <td>${adminUI.escapar(c.telefono || "—")}</td>
          <td>${adminUI.escapar(c.correo || "—")}</td>
          <td class="tabla__acciones">
            <button type="button" class="btn btn--borde btn--xs" data-editar="${c.idCliente}">
              Editar
            </button>
            ${
              puedeEliminar
                ? `<button type="button" class="btn btn--peligro btn--xs" data-eliminar="${c.idCliente}">
                    Eliminar
                  </button>`
                : ""
            }
          </td>
        </tr>`
      )
      .join("");

    const contenidoTabla = clientesCache.length
      ? `
        <div class="tabla-wrap">
          <table class="tabla">
            <thead>
              <tr>
                <th>Nombre</th>
                <th>Cédula</th>
                <th>Teléfono</th>
                <th>Correo</th>
                <th>Acciones</th>
              </tr>
            </thead>
            <tbody>${filas}</tbody>
          </table>
        </div>`
      : `
        <div class="vacio">
          <span class="pata pata--rosa"></span>
          <h3>Sin clientes</h3>
          <p>No se encontraron clientes con el criterio de búsqueda.</p>
        </div>`;

    return `
      <div class="toolbar">
        <form id="formFiltrosClientes" class="toolbar__filtros">
          <input
            type="search"
            id="filtroClienteBuscar"
            placeholder="Buscar por nombre o cédula..."
            value="${adminUI.escapar(filtroBuscar)}"
          />
          <button type="submit" class="btn btn--borde btn--sm">Buscar</button>
          ${
            filtroBuscar
              ? `<button type="button" id="btnLimpiarFiltroClientes" class="btn btn--borde btn--sm">Limpiar</button>`
              : ""
          }
        </form>

        <button type="button" id="btnNuevoCliente" class="btn btn--primario btn--sm">
          + Nuevo cliente
        </button>
      </div>

      ${contenidoTabla}
    `;
  }

  function abrirModalCliente(cliente = null) {
    const editando = Boolean(cliente);
    const titulo = editando ? `Editar cliente: ${cliente.nombre}` : "Registrar nuevo cliente";

    const html = `
      <form id="formCliente" class="form-grid">
        <div class="campo">
          <label for="clienteNombre">Nombre completo *</label>
          <input type="text" id="clienteNombre" maxlength="100" required value="${adminUI.escapar(cliente?.nombre || "")}" />
        </div>

        <div class="campo">
          <label for="clienteCedula">Cédula *</label>
          <input type="text" id="clienteCedula" maxlength="20" required value="${adminUI.escapar(cliente?.cedula || "")}" />
        </div>

        <div class="campo">
          <label for="clienteTelefono">Teléfono (opcional)</label>
          <input type="text" id="clienteTelefono" maxlength="20" value="${adminUI.escapar(cliente?.telefono || "")}" />
        </div>

        <div class="campo">
          <label for="clienteCorreo">Correo electrónico (opcional)</label>
          <input type="email" id="clienteCorreo" maxlength="100" value="${adminUI.escapar(cliente?.correo || "")}" />
        </div>

        <div class="modal__acciones">
          <button type="button" class="btn btn--borde" id="btnCancelarModalCliente">Cancelar</button>
          <button type="submit" class="btn btn--primario" id="btnGuardarCliente">
            ${editando ? "Guardar cambios" : "Registrar cliente"}
          </button>
        </div>
      </form>
    `;

    adminUI.abrirModal(titulo, html);

    document.getElementById("btnCancelarModalCliente")?.addEventListener("click", () => adminUI.cerrarModal());

    document.getElementById("formCliente")?.addEventListener("submit", async (e) => {
      e.preventDefault();
      const btn = document.getElementById("btnGuardarCliente");
      const telefono = document.getElementById("clienteTelefono").value.trim();
      const correo = document.getElementById("clienteCorreo").value.trim();

      const payload = {
        nombre: document.getElementById("clienteNombre").value.trim(),
        cedula: document.getElementById("clienteCedula").value.trim(),
        telefono: telefono || null,
        correo: correo || null,
      };

      btn.disabled = true;
      btn.textContent = "Guardando...";
      try {
        if (editando) {
          await api.put(`/clientes/${cliente.idCliente}`, payload);
          adminUI.mostrarToast("Cliente actualizado correctamente.", "ok");
        } else {
          await api.post("/clientes", payload);
          adminUI.mostrarToast("Cliente registrado correctamente.", "ok");
        }
        adminUI.cerrarModal();
        await cargarYRenderizar();
      } catch (err) {
        adminUI.mostrarToast(err.message, "error");
        btn.disabled = false;
        btn.textContent = editando ? "Guardar cambios" : "Registrar cliente";
      }
    });
  }

  async function eliminarCliente(idCliente) {
    const cliente = clientesCache.find((c) => c.idCliente === idCliente);
    const nombre = cliente ? cliente.nombre : `#${idCliente}`;
    if (!confirm(`¿Seguro que deseas eliminar al cliente "${nombre}"?`)) return;

    try {
      await api.delete(`/clientes/${idCliente}`);
      adminUI.mostrarToast("Cliente eliminado.", "ok");
      await cargarYRenderizar();
    } catch (err) {
      adminUI.mostrarToast(err.message, "error");
    }
  }

  function enlazarEventos() {
    const formFiltros = contenedorActual.querySelector("#formFiltrosClientes");
    const inputBuscar = contenedorActual.querySelector("#filtroClienteBuscar");

    formFiltros?.addEventListener("submit", async (e) => {
      e.preventDefault();
      filtroBuscar = inputBuscar.value.trim();
      await cargarYRenderizar();
    });

    contenedorActual.querySelector("#btnLimpiarFiltroClientes")?.addEventListener("click", async () => {
      filtroBuscar = "";
      await cargarYRenderizar();
    });

    contenedorActual.querySelector("#btnNuevoCliente")?.addEventListener("click", () => abrirModalCliente(null));

    contenedorActual.querySelectorAll("[data-editar]").forEach((btn) => {
      btn.addEventListener("click", () => {
        const id = Number(btn.dataset.editar);
        const cliente = clientesCache.find((c) => c.idCliente === id);
        if (cliente) abrirModalCliente(cliente);
      });
    });

    contenedorActual.querySelectorAll("[data-eliminar]").forEach((btn) => {
      btn.addEventListener("click", () => eliminarCliente(Number(btn.dataset.eliminar)));
    });
  }

  async function cargarYRenderizar() {
    const lista = await api.get("/clientes", { buscar: filtroBuscar });
    clientesCache = Array.isArray(lista) ? lista : [];
    contenedorActual.innerHTML = construirHtml();
    enlazarEventos();
  }

  async function renderClientes(contenedor) {
    contenedorActual = contenedor;
    await cargarYRenderizar();
  }

  adminUI.registrarModulo("clientes", {
    render: renderClientes,
  });
})();