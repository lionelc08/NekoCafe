// ============================================================
// NekoCafe.Web/admin/js/modulos/gatos.js
// CRUD de Gatos + creación de Razas (/api/gatos y /api/razas)
// ============================================================

(function () {
  let razasCache = [];
  let gatosCache = [];
  let contenedorActual = null;
  let filtros = { nombre: "", estado: "", idRaza: "" };

  function esAdmin() {
    if (typeof auth !== "undefined") {
      if (typeof auth.esAdmin === "function") return auth.esAdmin();
      if (typeof auth.obtenerSesion === "function") return auth.obtenerSesion()?.rol === "Admin";
      if (typeof auth.obtenerUsuario === "function") return auth.obtenerUsuario()?.rol === "Admin";
    }
    return false;
  }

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

  function mostrarFecha(valor) {
    if (!valor) return "—";
    if (typeof adminUI.formatoFecha === "function") return adminUI.formatoFecha(valor);
    const [y, m, d] = String(valor).slice(0, 10).split("-");
    return d && m && y ? `${d}/${m}/${y}` : String(valor);
  }

  function badgeEstado(estado) {
    if (estado === "Disponible") return "badge--ok";
    if (estado === "Adoptado") return "badge--alerta";
    return "badge--neutro";
  }

  function textoSexo(sexo) {
    if (sexo === "H") return "Hembra";
    if (sexo === "M") return "Macho";
    return sexo || "—";
  }

  function construirQueryGatos() {
    const params = new URLSearchParams();
    if (filtros.nombre.trim()) params.set("nombre", filtros.nombre.trim());
    if (filtros.estado) params.set("estado", filtros.estado);
    if (filtros.idRaza) params.set("idRaza", filtros.idRaza);
    const qs = params.toString();
    return qs ? `/gatos?${qs}` : "/gatos";
  }

  function opcionesRazasHtml(seleccionada = "") {
    return razasCache
      .map(
        (r) =>
          `<option value="${r.idRaza}" ${String(r.idRaza) === String(seleccionada) ? "selected" : ""}>
            ${adminUI.escapar(r.nombre)}
          </option>`
      )
      .join("");
  }

  function construirHtml() {
    const puedeEliminar = esAdmin();

    const filas = gatosCache.length
      ? gatosCache
          .map(
            (g) => `
          <tr>
            <td><strong>${adminUI.escapar(g.nombre)}</strong></td>
            <td>${adminUI.escapar(g.razaNombre)}</td>
            <td>${adminUI.escapar(textoSexo(g.sexo))}</td>
            <td>${adminUI.escapar(mostrarFecha(g.fechaNacimiento))}</td>
            <td>${adminUI.escapar(mostrarFecha(g.fechaIngreso))}</td>
            <td>
              <span class="badge ${badgeEstado(g.estado)}">
                ${adminUI.escapar(g.estado)}
              </span>
            </td>
            <td class="tabla__acciones">
              <button type="button" class="btn btn--borde btn--xs" data-editar="${g.idGato}">
                Editar
              </button>
              ${
                puedeEliminar
                  ? `<button type="button" class="btn btn--peligro btn--xs" data-eliminar="${g.idGato}">
                      Eliminar
                    </button>`
                  : ""
              }
            </td>
          </tr>`
          )
          .join("")
      : "";

    const contenidoTabla = gatosCache.length
      ? `
        <div class="tabla-wrap">
          <table class="tabla">
            <thead>
              <tr>
                <th>Nombre</th>
                <th>Raza</th>
                <th>Sexo</th>
                <th>Nacimiento</th>
                <th>Ingreso</th>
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
          <h3>Sin resultados</h3>
          <p>No se encontraron gatos con los filtros seleccionados.</p>
        </div>`;

    return `
      <div class="toolbar">
        <form id="formFiltrosGatos" class="toolbar__filtros">
          <input
            type="search"
            id="filtroGatoNombre"
            placeholder="Buscar por nombre..."
            value="${adminUI.escapar(filtros.nombre)}"
          />
          <select id="filtroGatoEstado">
            <option value="">Todos los estados</option>
            <option value="Disponible" ${filtros.estado === "Disponible" ? "selected" : ""}>Disponible</option>
            <option value="Residente" ${filtros.estado === "Residente" ? "selected" : ""}>Residente</option>
            <option value="Adoptado" ${filtros.estado === "Adoptado" ? "selected" : ""}>Adoptado</option>
          </select>
          <select id="filtroGatoRaza">
            <option value="">Todas las razas</option>
            ${opcionesRazasHtml(filtros.idRaza)}
          </select>
          <button type="submit" class="btn btn--borde btn--sm">Filtrar</button>
        </form>

        <div class="tabla__acciones">
          <button type="button" id="btnNuevaRaza" class="btn btn--borde btn--sm">+ Nueva raza</button>
          <button type="button" id="btnNuevoGato" class="btn btn--primario btn--sm">+ Nuevo gato</button>
        </div>
      </div>

      ${contenidoTabla}
    `;
  }

  function abrirModalGato(gato = null) {
    const editando = Boolean(gato);
    const titulo = editando ? `Editar gato: ${gato.nombre}` : "Registrar nuevo gato";

    const html = `
      <form id="formGato" class="form-grid">
        <div class="campo">
          <label for="gatoNombre">Nombre *</label>
          <input type="text" id="gatoNombre" maxlength="50" required value="${adminUI.escapar(gato?.nombre || "")}" />
        </div>

        <div class="campo">
          <label for="gatoRaza">Raza *</label>
          <select id="gatoRaza" required>
            <option value="">Seleccione una raza...</option>
            ${opcionesRazasHtml(gato?.idRaza || "")}
          </select>
        </div>

        <div class="campo">
          <label for="gatoSexo">Sexo *</label>
          <select id="gatoSexo" required>
            <option value="M" ${(gato?.sexo || "M") === "M" ? "selected" : ""}>Macho (M)</option>
            <option value="H" ${gato?.sexo === "H" ? "selected" : ""}>Hembra (H)</option>
          </select>
        </div>

        <div class="campo">
          <label for="gatoEstado">Estado *</label>
          <select id="gatoEstado" required>
            <option value="Disponible" ${(gato?.estado || "Disponible") === "Disponible" ? "selected" : ""}>Disponible</option>
            <option value="Residente" ${gato?.estado === "Residente" ? "selected" : ""}>Residente</option>
            <option value="Adoptado" ${gato?.estado === "Adoptado" ? "selected" : ""}>Adoptado</option>
          </select>
        </div>

        <div class="campo">
          <label for="gatoNacimiento">Fecha de nacimiento (opcional)</label>
          <input type="date" id="gatoNacimiento" value="${aInputFecha(gato?.fechaNacimiento)}" />
        </div>

        <div class="campo">
          <label for="gatoIngreso">Fecha de ingreso *</label>
          <input type="date" id="gatoIngreso" required value="${aInputFecha(gato?.fechaIngreso) || hoyLocal()}" />
        </div>

        <div class="modal__acciones">
          <button type="button" class="btn btn--borde" id="btnCancelarModalGato">Cancelar</button>
          <button type="submit" class="btn btn--primario" id="btnGuardarGato">
            ${editando ? "Guardar cambios" : "Registrar gato"}
          </button>
        </div>
      </form>
    `;

    adminUI.abrirModal(titulo, html);

    document.getElementById("btnCancelarModalGato")?.addEventListener("click", () => adminUI.cerrarModal());

    document.getElementById("formGato")?.addEventListener("submit", async (e) => {
      e.preventDefault();
      const btn = document.getElementById("btnGuardarGato");
      const nacimientoVal = document.getElementById("gatoNacimiento").value;

      const payload = {
        nombre: document.getElementById("gatoNombre").value.trim(),
        idRaza: Number(document.getElementById("gatoRaza").value),
        fechaNacimiento: nacimientoVal || null,
        sexo: document.getElementById("gatoSexo").value,
        estado: document.getElementById("gatoEstado").value,
        fechaIngreso: document.getElementById("gatoIngreso").value,
      };

      btn.disabled = true;
      btn.textContent = "Guardando...";
      try {
        if (editando) {
          await api.put(`/gatos/${gato.idGato}`, payload);
          adminUI.mostrarToast("Gato actualizado correctamente.", "ok");
        } else {
          await api.post("/gatos", payload);
          adminUI.mostrarToast("Gato registrado correctamente.", "ok");
        }
        adminUI.cerrarModal();
        await cargarYRenderizar();
      } catch (err) {
        adminUI.mostrarToast(err.message, "error");
        btn.disabled = false;
        btn.textContent = editando ? "Guardar cambios" : "Registrar gato";
      }
    });
  }

  function abrirModalRaza() {
    const html = `
      <form id="formRaza" class="form-grid">
        <div class="campo">
          <label for="razaNombre">Nombre de la raza *</label>
          <input type="text" id="razaNombre" maxlength="50" required placeholder="Ej. Siamés" />
        </div>

        <div class="campo">
          <label for="razaImagen">Ruta de imagen (opcional)</label>
          <input type="text" id="razaImagen" maxlength="255" placeholder="Ej. imagenes/razas/siames.jpg" />
        </div>

        <div class="modal__acciones">
          <button type="button" class="btn btn--borde" id="btnCancelarModalRaza">Cancelar</button>
          <button type="submit" class="btn btn--primario" id="btnGuardarRaza">Guardar raza</button>
        </div>
      </form>
    `;

    adminUI.abrirModal("Nueva raza", html);

    document.getElementById("btnCancelarModalRaza")?.addEventListener("click", () => adminUI.cerrarModal());

    document.getElementById("formRaza")?.addEventListener("submit", async (e) => {
      e.preventDefault();
      const btn = document.getElementById("btnGuardarRaza");
      const imagen = document.getElementById("razaImagen").value.trim();

      const payload = {
        nombre: document.getElementById("razaNombre").value.trim(),
        imagenRuta: imagen || null,
      };

      btn.disabled = true;
      btn.textContent = "Guardando...";
      try {
        await api.post("/razas", payload);
        adminUI.mostrarToast("Raza agregada correctamente.", "ok");
        adminUI.cerrarModal();
        await cargarYRenderizar(true);
      } catch (err) {
        adminUI.mostrarToast(err.message, "error");
        btn.disabled = false;
        btn.textContent = "Guardar raza";
      }
    });
  }

  async function eliminarGato(idGato) {
    const gato = gatosCache.find((g) => g.idGato === idGato);
    const nombre = gato ? gato.nombre : `#${idGato}`;
    if (!confirm(`¿Seguro que deseas eliminar a "${nombre}"?`)) return;

    try {
      await api.delete(`/gatos/${idGato}`);
      adminUI.mostrarToast("Gato eliminado.", "ok");
      await cargarYRenderizar();
    } catch (err) {
      adminUI.mostrarToast(err.message, "error");
    }
  }

  function enlazarEventos() {
    const formFiltros = contenedorActual.querySelector("#formFiltrosGatos");
    const inputNombre = contenedorActual.querySelector("#filtroGatoNombre");
    const selectEstado = contenedorActual.querySelector("#filtroGatoEstado");
    const selectRaza = contenedorActual.querySelector("#filtroGatoRaza");

    const aplicarFiltros = async (e) => {
      if (e) e.preventDefault();
      filtros.nombre = inputNombre.value;
      filtros.estado = selectEstado.value;
      filtros.idRaza = selectRaza.value;
      await cargarYRenderizar();
    };

    formFiltros?.addEventListener("submit", aplicarFiltros);
    selectEstado?.addEventListener("change", aplicarFiltros);
    selectRaza?.addEventListener("change", aplicarFiltros);

    contenedorActual.querySelector("#btnNuevoGato")?.addEventListener("click", () => abrirModalGato(null));
    contenedorActual.querySelector("#btnNuevaRaza")?.addEventListener("click", () => abrirModalRaza());

    contenedorActual.querySelectorAll("[data-editar]").forEach((btn) => {
      btn.addEventListener("click", () => {
        const id = Number(btn.dataset.editar);
        const gato = gatosCache.find((g) => g.idGato === id);
        if (gato) abrirModalGato(gato);
      });
    });

    contenedorActual.querySelectorAll("[data-eliminar]").forEach((btn) => {
      btn.addEventListener("click", () => eliminarGato(Number(btn.dataset.eliminar)));
    });
  }

  async function cargarYRenderizar(recargarRazas = false) {
    if (recargarRazas || !razasCache.length) {
      const [razas, gatos] = await Promise.all([api.get("/razas"), api.get(construirQueryGatos())]);
      razasCache = Array.isArray(razas) ? razas : [];
      gatosCache = Array.isArray(gatos) ? gatos : [];
    } else {
      const gatos = await api.get(construirQueryGatos());
      gatosCache = Array.isArray(gatos) ? gatos : [];
    }

    contenedorActual.innerHTML = construirHtml();
    enlazarEventos();
  }

  async function renderGatos(contenedor) {
    contenedorActual = contenedor;
    await cargarYRenderizar(true);
  }

  adminUI.registrarModulo("gatos", {
    render: renderGatos,
  });
})();