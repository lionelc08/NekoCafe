// ============================================================
// NekoCafe.Web/admin/js/modulos/usuarios.js
// Gestión de Usuarios y Roles (/api/usuarios - Solo Admin)
// ============================================================

(function () {
  let usuariosCache = [];
  let contenedorActual = null;
  let filtroTexto = "";

  function filtrarUsuarios() {
    const q = filtroTexto.trim().toLowerCase();
    if (!q) return usuariosCache;
    return usuariosCache.filter((u) =>
      [u.nombreUsuario, u.nombreCompleto, u.rol].some((v) => String(v || "").toLowerCase().includes(q))
    );
  }

  function construirHtml() {
    const lista = filtrarUsuarios();
    const actual = auth.obtenerUsuario();

    const filas = lista
      .map((u) => {
        const esMismoUsuario =
          actual && String(actual.usuario || "").toLowerCase() === String(u.nombreUsuario || "").toLowerCase();

        return `
          <tr>
            <td>
              <strong>${adminUI.escapar(u.nombreUsuario)}</strong>
              ${esMismoUsuario ? ` <span class="badge badge--neutro">Tú</span>` : ""}
            </td>
            <td>${adminUI.escapar(u.nombreCompleto)}</td>
            <td>
              <span class="badge ${u.rol === "Admin" ? "badge--alerta" : "badge--neutro"}">
                ${adminUI.escapar(u.rol)}
              </span>
            </td>
            <td>
              <span class="badge ${u.activo ? "badge--ok" : "badge--error"}">
                ${u.activo ? "Activo" : "Inactivo"}
              </span>
            </td>
            <td class="tabla__acciones">
              <button type="button" class="btn btn--borde btn--xs" data-editar="${u.idUsuario}">
                Editar
              </button>
              <button
                type="button"
                class="btn btn--peligro btn--xs"
                data-eliminar="${u.idUsuario}"
                ${esMismoUsuario ? "disabled title='No puedes eliminar tu propia cuenta'" : ""}
              >
                Eliminar
              </button>
            </td>
          </tr>`;
      })
      .join("");

    const contenidoTabla = lista.length
      ? `
        <div class="tabla-wrap">
          <table class="tabla">
            <thead>
              <tr>
                <th>Usuario</th>
                <th>Nombre completo</th>
                <th>Rol</th>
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
          <h3>Sin usuarios</h3>
          <p>No se encontraron cuentas con ese criterio.</p>
        </div>`;

    return `
      <div class="toolbar">
        <div class="toolbar__filtros">
          <input
            type="search"
            id="filtroUsuarioTexto"
            placeholder="Buscar por usuario, nombre o rol..."
            value="${adminUI.escapar(filtroTexto)}"
          />
        </div>

        <button type="button" id="btnNuevoUsuario" class="btn btn--primario btn--sm">
          + Nuevo usuario
        </button>
      </div>

      ${contenidoTabla}
    `;
  }

  function abrirModalUsuario(usuario = null) {
    const editando = Boolean(usuario);
    const titulo = editando ? `Editar usuario: ${usuario.nombreUsuario}` : "Crear nuevo usuario";

    const html = `
      <form id="formUsuario" class="form-grid">
        <div class="campo">
          <label for="usrNombreUsuario">Nombre de usuario *</label>
          <input
            type="text"
            id="usrNombreUsuario"
            maxlength="30"
            required
            value="${adminUI.escapar(usuario?.nombreUsuario || "")}"
          />
        </div>

        <div class="campo">
          <label for="usrNombreCompleto">Nombre completo *</label>
          <input
            type="text"
            id="usrNombreCompleto"
            maxlength="100"
            required
            value="${adminUI.escapar(usuario?.nombreCompleto || "")}"
          />
        </div>

        <div class="campo">
          <label for="usrPassword">
            ${editando ? "Nueva contraseña (dejar vacío para mantener la actual)" : "Contraseña (mín. 4 caracteres) *"}
          </label>
          <input
            type="password"
            id="usrPassword"
            minlength="4"
            ${editando ? "" : "required"}
            autocomplete="new-password"
            placeholder="${editando ? "Opcional" : "••••••••"}"
          />
        </div>

        <div class="campo">
          <label for="usrRol">Rol *</label>
          <select id="usrRol" required>
            <option value="Empleado" ${(usuario?.rol || "Empleado") === "Empleado" ? "selected" : ""}>Empleado</option>
            <option value="Admin" ${usuario?.rol === "Admin" ? "selected" : ""}>Admin</option>
          </select>
        </div>

        <div class="campo">
          <label style="display:flex;align-items:center;gap:.5rem;cursor:pointer">
            <input type="checkbox" id="usrActivo" ${(usuario?.activo ?? true) ? "checked" : ""} />
            Cuenta activa
          </label>
        </div>

        <div class="modal__acciones">
          <button type="button" class="btn btn--borde" id="btnCancelarModalUsr">Cancelar</button>
          <button type="submit" class="btn btn--primario" id="btnGuardarUsr">
            ${editando ? "Guardar cambios" : "Crear usuario"}
          </button>
        </div>
      </form>
    `;

    adminUI.abrirModal(titulo, html);

    document.getElementById("btnCancelarModalUsr")?.addEventListener("click", () => adminUI.cerrarModal());

    document.getElementById("formUsuario")?.addEventListener("submit", async (e) => {
      e.preventDefault();
      const btn = document.getElementById("btnGuardarUsr");
      const passVal = document.getElementById("usrPassword").value;

      const payload = {
        nombreUsuario: document.getElementById("usrNombreUsuario").value.trim(),
        nombreCompleto: document.getElementById("usrNombreCompleto").value.trim(),
        rol: document.getElementById("usrRol").value,
        activo: document.getElementById("usrActivo").checked,
      };

      if (editando) {
        payload.password = passVal.trim() ? passVal : null;
      } else {
        payload.password = passVal;
      }

      btn.disabled = true;
      btn.textContent = "Guardando...";
      try {
        if (editando) {
          await api.put(`/usuarios/${usuario.idUsuario}`, payload);
          adminUI.mostrarToast("Usuario actualizado correctamente.", "ok");
        } else {
          await api.post("/usuarios", payload);
          adminUI.mostrarToast("Usuario creado correctamente.", "ok");
        }
        adminUI.cerrarModal();
        await cargarYRenderizar();
      } catch (err) {
        adminUI.mostrarToast(err.message, "error");
        btn.disabled = false;
        btn.textContent = editando ? "Guardar cambios" : "Crear usuario";
      }
    });
  }

  async function eliminarUsuario(idUsuario) {
    const usr = usuariosCache.find((u) => u.idUsuario === idUsuario);
    const nombre = usr ? usr.nombreUsuario : `#${idUsuario}`;
    if (!confirm(`¿Seguro que deseas eliminar al usuario "${nombre}"?`)) return;

    try {
      await api.delete(`/usuarios/${idUsuario}`);
      adminUI.mostrarToast("Usuario eliminado.", "ok");
      await cargarYRenderizar();
    } catch (err) {
      adminUI.mostrarToast(err.message, "error");
    }
  }

  function enlazarEventos() {
    const inputFiltro = contenedorActual.querySelector("#filtroUsuarioTexto");
    inputFiltro?.addEventListener("input", (e) => {
      filtroTexto = e.target.value;
      contenedorActual.innerHTML = construirHtml();
      enlazarEventos();
      const nuevoInput = contenedorActual.querySelector("#filtroUsuarioTexto");
      if (nuevoInput) {
        nuevoInput.focus();
        nuevoInput.setSelectionRange(filtroTexto.length, filtroTexto.length);
      }
    });

    contenedorActual.querySelector("#btnNuevoUsuario")?.addEventListener("click", () => abrirModalUsuario(null));

    contenedorActual.querySelectorAll("[data-editar]").forEach((btn) => {
      btn.addEventListener("click", () => {
        const id = Number(btn.dataset.editar);
        const usr = usuariosCache.find((u) => u.idUsuario === id);
        if (usr) abrirModalUsuario(usr);
      });
    });

    contenedorActual.querySelectorAll("[data-eliminar]").forEach((btn) => {
      btn.addEventListener("click", () => eliminarUsuario(Number(btn.dataset.eliminar)));
    });
  }

  async function cargarYRenderizar() {
    const lista = await api.get("/usuarios");
    usuariosCache = Array.isArray(lista) ? lista : [];
    contenedorActual.innerHTML = construirHtml();
    enlazarEventos();
  }

  async function renderUsuarios(contenedor) {
    contenedorActual = contenedor;
    await cargarYRenderizar();
  }

  adminUI.registrarModulo("usuarios", {
    render: renderUsuarios,
  });
})();