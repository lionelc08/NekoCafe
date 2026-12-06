// ============================================================
// NekoCafe.Web/admin/js/modulos/pedidos.js
// Inventario (Productos) y Pedidos de Restock (/api/productos y /api/pedidos)
// ============================================================

(function () {
  let vistaActiva = "productos"; // "productos" | "pedidos"
  let productosCache = [];
  let todosProductosCache = [];
  let pedidosCache = [];
  let contenedorActual = null;

  let filtroProd = { buscar: "", categoria: "" };
  let filtroPed = { proveedor: "", estado: "" };

  function hoyLocal() {
    const d = new Date();
    const y = d.getFullYear();
    const m = String(d.getMonth() + 1).padStart(2, "0");
    const day = String(d.getDate()).padStart(2, "0");
    return `${y}-${m}-${day}`;
  }

  function categoriasUnicas() {
    const set = new Set(todosProductosCache.map((p) => p.categoria).filter(Boolean));
    return Array.from(set).sort();
  }

  function badgeStock(stock) {
    const n = Number(stock ?? 0);
    if (n <= 0) return `<span class="badge badge--error">Agotado (0)</span>`;
    if (n < 10) return `<span class="badge badge--alerta">${n} (Bajo)</span>`;
    return `<span class="badge badge--ok">${n}</span>`;
  }

  function badgeEstadoPedido(estado) {
    if (estado === "Recibido") return "badge--ok";
    if (estado === "Pendiente") return "badge--alerta";
    if (estado === "Cancelado") return "badge--error";
    return "badge--neutro";
  }

  function construirTabsHtml() {
    const bajos = todosProductosCache.filter((p) => Number(p.stock) < 10).length;
    const pendientes = pedidosCache.filter((p) => p.estado === "Pendiente").length;

    return `
      <div class="toolbar">
        <div class="toolbar__filtros">
          <button
            type="button"
            class="btn btn--sm ${vistaActiva === "productos" ? "btn--primario" : "btn--borde"}"
            data-tab="productos"
          >
            Productos (${todosProductosCache.length})${bajos ? ` · ${bajos} bajo stock` : ""}
          </button>
          <button
            type="button"
            class="btn btn--sm ${vistaActiva === "pedidos" ? "btn--primario" : "btn--borde"}"
            data-tab="pedidos"
          >
            Pedidos de restock (${pedidosCache.length})${pendientes ? ` · ${pendientes} pend.` : ""}
          </button>
        </div>

        <button
          type="button"
          id="${vistaActiva === "productos" ? "btnNuevoProducto" : "btnNuevoPedido"}"
          class="btn btn--primario btn--sm"
        >
          ${vistaActiva === "productos" ? "+ Nuevo producto" : "+ Nuevo pedido"}
        </button>
      </div>
    `;
  }

  function construirVistaProductos() {
    const puedeEliminar = auth.esAdmin();
    const categorias = categoriasUnicas();

    const filas = productosCache
      .map(
        (p) => `
        <tr>
          <td><strong>${adminUI.escapar(p.nombre)}</strong></td>
          <td>${adminUI.escapar(p.categoria)}</td>
          <td>${adminUI.escapar(adminUI.formatoMoneda(p.precio))}</td>
          <td>${badgeStock(p.stock)}</td>
          <td class="tabla__acciones">
            <button type="button" class="btn btn--borde btn--xs" data-editar-prod="${p.idProducto}">
              Editar
            </button>
            ${
              puedeEliminar
                ? `<button type="button" class="btn btn--peligro btn--xs" data-eliminar-prod="${p.idProducto}">
                    Eliminar
                  </button>`
                : ""
            }
          </td>
        </tr>`
      )
      .join("");

    const tabla = productosCache.length
      ? `
        <div class="tabla-wrap">
          <table class="tabla">
            <thead>
              <tr>
                <th>Producto</th>
                <th>Categoría</th>
                <th>Precio</th>
                <th>Stock</th>
                <th>Acciones</th>
              </tr>
            </thead>
            <tbody>${filas}</tbody>
          </table>
        </div>`
      : `
        <div class="vacio">
          <span class="pata pata--rosa"></span>
          <h3>Sin productos</h3>
          <p>No se encontraron productos con los filtros aplicados.</p>
        </div>`;

    return `
      <div class="toolbar">
        <form id="formFiltrosProductos" class="toolbar__filtros">
          <input
            type="search"
            id="filtroProdBuscar"
            placeholder="Buscar producto..."
            value="${adminUI.escapar(filtroProd.buscar)}"
          />
          <select id="filtroProdCategoria">
            <option value="">Todas las categorías</option>
            ${categorias
              .map(
                (c) =>
                  `<option value="${adminUI.escapar(c)}" ${filtroProd.categoria === c ? "selected" : ""}>
                    ${adminUI.escapar(c)}
                  </option>`
              )
              .join("")}
          </select>
          <button type="submit" class="btn btn--borde btn--sm">Filtrar</button>
        </form>
      </div>
      ${tabla}
    `;
  }

  function construirVistaPedidos() {
    const filas = pedidosCache
      .map(
        (p) => `
        <tr>
          <td><strong>#${p.idPedido}</strong></td>
          <td>${adminUI.escapar(p.proveedor)}</td>
          <td>${adminUI.escapar(adminUI.formatoFecha(p.fechaPedido))}</td>
          <td>${adminUI.escapar(p.fechaEntrega ? adminUI.formatoFecha(p.fechaEntrega) : "—")}</td>
          <td>${adminUI.escapar(p.pedidoPor)}</td>
          <td><strong>${adminUI.escapar(adminUI.formatoMoneda(p.total))}</strong></td>
          <td>
            <span class="badge ${badgeEstadoPedido(p.estado)}">
              ${adminUI.escapar(p.estado)}
            </span>
          </td>
          <td class="tabla__acciones">
            <button type="button" class="btn btn--borde btn--xs" data-ver-pedido="${p.idPedido}">
              Ver detalle
            </button>
            ${
              p.estado === "Pendiente"
                ? `
                  <button type="button" class="btn btn--primario btn--xs" data-recibir-pedido="${p.idPedido}">
                    Recibir
                  </button>
                  <button type="button" class="btn btn--peligro btn--xs" data-cancelar-pedido="${p.idPedido}">
                    Cancelar
                  </button>`
                : ""
            }
          </td>
        </tr>`
      )
      .join("");

    const tabla = pedidosCache.length
      ? `
        <div class="tabla-wrap">
          <table class="tabla">
            <thead>
              <tr>
                <th>#</th>
                <th>Proveedor</th>
                <th>Fecha pedido</th>
                <th>Entrega</th>
                <th>Pedido por</th>
                <th>Total</th>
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
          <h3>Sin pedidos</h3>
          <p>No hay pedidos de restock con los filtros seleccionados.</p>
        </div>`;

    return `
      <div class="toolbar">
        <form id="formFiltrosPedidos" class="toolbar__filtros">
          <input
            type="search"
            id="filtroPedProveedor"
            placeholder="Buscar proveedor..."
            value="${adminUI.escapar(filtroPed.proveedor)}"
          />
          <select id="filtroPedEstado">
            <option value="">Todos los estados</option>
            <option value="Pendiente" ${filtroPed.estado === "Pendiente" ? "selected" : ""}>Pendiente</option>
            <option value="Recibido" ${filtroPed.estado === "Recibido" ? "selected" : ""}>Recibido</option>
            <option value="Cancelado" ${filtroPed.estado === "Cancelado" ? "selected" : ""}>Cancelado</option>
          </select>
          <button type="submit" class="btn btn--borde btn--sm">Filtrar</button>
        </form>
      </div>
      ${tabla}
    `;
  }

  // ===== Modales de Productos =====
  function abrirModalProducto(producto = null) {
    const editando = Boolean(producto);
    const titulo = editando ? `Editar producto: ${producto.nombre}` : "Nuevo producto";

    const html = `
      <form id="formProducto" class="form-grid">
        <div class="campo">
          <label for="prodNombre">Nombre *</label>
          <input type="text" id="prodNombre" maxlength="80" required value="${adminUI.escapar(producto?.nombre || "")}" />
        </div>

        <div class="campo">
          <label for="prodCategoria">Categoría *</label>
          <input
            type="text"
            id="prodCategoria"
            maxlength="30"
            required
            placeholder="Ej. Bebida, Postre, Insumo"
            value="${adminUI.escapar(producto?.categoria || "")}"
          />
        </div>

        <div class="campo">
          <label for="prodPrecio">Precio (USD) *</label>
          <input
            type="number"
            id="prodPrecio"
            step="0.01"
            min="0.01"
            required
            value="${producto ? Number(producto.precio).toFixed(2) : ""}"
          />
        </div>

        <div class="campo">
          <label for="prodStock">Stock actual *</label>
          <input
            type="number"
            id="prodStock"
            step="1"
            min="0"
            required
            value="${producto?.stock ?? 0}"
          />
        </div>

        <div class="modal__acciones">
          <button type="button" class="btn btn--borde" id="btnCancelarModalProd">Cancelar</button>
          <button type="submit" class="btn btn--primario" id="btnGuardarProd">
            ${editando ? "Guardar cambios" : "Registrar producto"}
          </button>
        </div>
      </form>
    `;

    adminUI.abrirModal(titulo, html);

    document.getElementById("btnCancelarModalProd")?.addEventListener("click", () => adminUI.cerrarModal());

    document.getElementById("formProducto")?.addEventListener("submit", async (e) => {
      e.preventDefault();
      const btn = document.getElementById("btnGuardarProd");

      const payload = {
        nombre: document.getElementById("prodNombre").value.trim(),
        categoria: document.getElementById("prodCategoria").value.trim(),
        precio: Number(document.getElementById("prodPrecio").value),
        stock: Number(document.getElementById("prodStock").value),
      };

      btn.disabled = true;
      btn.textContent = "Guardando...";
      try {
        if (editando) {
          await api.put(`/productos/${producto.idProducto}`, payload);
          adminUI.mostrarToast("Producto actualizado correctamente.", "ok");
        } else {
          await api.post("/productos", payload);
          adminUI.mostrarToast("Producto registrado correctamente.", "ok");
        }
        adminUI.cerrarModal();
        await cargarYRenderizar();
      } catch (err) {
        adminUI.mostrarToast(err.message, "error");
        btn.disabled = false;
        btn.textContent = editando ? "Guardar cambios" : "Registrar producto";
      }
    });
  }

  async function eliminarProducto(idProducto) {
    const prod = todosProductosCache.find((p) => p.idProducto === idProducto);
    const nombre = prod ? prod.nombre : `#${idProducto}`;
    if (!confirm(`¿Seguro que deseas eliminar el producto "${nombre}"?`)) return;

    try {
      await api.delete(`/productos/${idProducto}`);
      adminUI.mostrarToast("Producto eliminado.", "ok");
      await cargarYRenderizar();
    } catch (err) {
      adminUI.mostrarToast(err.message, "error");
    }
  }

  // ===== Modales de Pedidos =====
  function abrirModalDetallePedido(pedido) {
    const detalles = Array.isArray(pedido.detalles) ? pedido.detalles : [];
    const filas = detalles
      .map(
        (d) => `
        <tr>
          <td>${adminUI.escapar(d.productoNombre)}</td>
          <td>${adminUI.escapar(d.cantidad)}</td>
          <td>${adminUI.escapar(adminUI.formatoMoneda(d.costoUnitario))}</td>
          <td><strong>${adminUI.escapar(adminUI.formatoMoneda(d.subtotal))}</strong></td>
        </tr>`
      )
      .join("");

    const html = `
      <p><strong>Proveedor:</strong> ${adminUI.escapar(pedido.proveedor)}</p>
      <p><strong>Estado:</strong> <span class="badge ${badgeEstadoPedido(pedido.estado)}">${adminUI.escapar(pedido.estado)}</span></p>
      <p><strong>Fecha pedido:</strong> ${adminUI.escapar(adminUI.formatoFecha(pedido.fechaPedido))}</p>
      ${
        pedido.fechaEntrega
          ? `<p><strong>Fecha entrega:</strong> ${adminUI.escapar(adminUI.formatoFecha(pedido.fechaEntrega))}</p>`
          : ""
      }
      <div class="tabla-wrap" style="margin-top:1rem">
        <table class="tabla">
          <thead>
            <tr>
              <th>Producto</th>
              <th>Cant.</th>
              <th>Costo unit.</th>
              <th>Subtotal</th>
            </tr>
          </thead>
          <tbody>${filas || `<tr><td colspan="4">Sin detalle registrado.</td></tr>`}</tbody>
        </table>
      </div>
      <p style="text-align:right;margin-top:1rem">
        <strong>Total: ${adminUI.escapar(adminUI.formatoMoneda(pedido.total))}</strong>
      </p>
      <div class="modal__acciones">
        <button type="button" class="btn btn--borde" id="btnCerrarDetallePed">Cerrar</button>
      </div>
    `;

    adminUI.abrirModal(`Detalle de Pedido #${pedido.idPedido}`, html);
    document.getElementById("btnCerrarDetallePed")?.addEventListener("click", () => adminUI.cerrarModal());
  }

  function filaDetallePedidoHtml() {
    const opciones = todosProductosCache
      .map(
        (p) =>
          `<option value="${p.idProducto}" data-precio="${p.precio}">
            ${adminUI.escapar(p.nombre)} (Stock: ${p.stock})
          </option>`
      )
      .join("");

    return `
      <div class="detalle-fila" style="display:grid;grid-template-columns:2fr 1fr 1fr auto;gap:.5rem;align-items:end;margin-bottom:.6rem">
        <div class="campo" style="margin:0">
          <label>Producto *</label>
          <select class="det-producto" required>
            <option value="">Seleccione...</option>
            ${opciones}
          </select>
        </div>
        <div class="campo" style="margin:0">
          <label>Cant. *</label>
          <input type="number" class="det-cantidad" min="1" step="1" value="10" required />
        </div>
        <div class="campo" style="margin:0">
          <label>Costo *</label>
          <input type="number" class="det-costo" min="0.01" step="0.01" value="1.00" required />
        </div>
        <button type="button" class="btn btn--peligro btn--xs btn-quitar-fila" title="Quitar">✕</button>
      </div>
    `;
  }

  function abrirModalNuevoPedido() {
    if (!todosProductosCache.length) {
      adminUI.mostrarToast("Primero registra productos en el inventario.", "error");
      return;
    }

    const html = `
      <form id="formPedido" class="form-grid">
        <div class="campo">
          <label for="pedProveedor">Proveedor *</label>
          <input type="text" id="pedProveedor" maxlength="100" required placeholder="Ej. Distribuidora Café PTY" />
        </div>

        <div class="campo">
          <label for="pedFecha">Fecha del pedido</label>
          <input type="date" id="pedFecha" value="${hoyLocal()}" />
        </div>

        <div class="campo">
          <div style="display:flex;justify-content:space-between;align-items:center;margin-bottom:.5rem">
            <strong>Productos a solicitar</strong>
            <button type="button" id="btnAgregarLineaPedido" class="btn btn--borde btn--xs">+ Agregar producto</button>
          </div>
          <div id="contenedorLineasPedido">${filaDetallePedidoHtml()}</div>
          <p style="text-align:right;margin-top:.5rem">
            <strong>Total estimado: <span id="totalPedidoPreview">$0.00</span></strong>
          </p>
        </div>

        <div class="modal__acciones">
          <button type="button" class="btn btn--borde" id="btnCancelarModalPed">Cancelar</button>
          <button type="submit" class="btn btn--primario" id="btnGuardarPed">Crear pedido</button>
        </div>
      </form>
    `;

    adminUI.abrirModal("Nuevo pedido de restock", html);

    const contLineas = document.getElementById("contenedorLineasPedido");
    const totalPreview = document.getElementById("totalPedidoPreview");

    function recalcularTotal() {
      let total = 0;
      contLineas.querySelectorAll(".detalle-fila").forEach((fila) => {
        const cant = Number(fila.querySelector(".det-cantidad").value) || 0;
        const costo = Number(fila.querySelector(".det-costo").value) || 0;
        total += cant * costo;
      });
      totalPreview.textContent = adminUI.formatoMoneda(total);
    }

    contLineas.addEventListener("input", recalcularTotal);
    contLineas.addEventListener("click", (e) => {
      if (e.target.classList.contains("btn-quitar-fila")) {
        const filas = contLineas.querySelectorAll(".detalle-fila");
        if (filas.length > 1) {
          e.target.closest(".detalle-fila").remove();
          recalcularTotal();
        } else {
          adminUI.mostrarToast("El pedido debe tener al menos un producto.", "error");
        }
      }
    });

    document.getElementById("btnAgregarLineaPedido")?.addEventListener("click", () => {
      contLineas.insertAdjacentHTML("beforeend", filaDetallePedidoHtml());
      recalcularTotal();
    });

    document.getElementById("btnCancelarModalPed")?.addEventListener("click", () => adminUI.cerrarModal());

    recalcularTotal();

    document.getElementById("formPedido")?.addEventListener("submit", async (e) => {
      e.preventDefault();
      const btn = document.getElementById("btnGuardarPed");

      const detalles = [];
      contLineas.querySelectorAll(".detalle-fila").forEach((fila) => {
        const idProducto = Number(fila.querySelector(".det-producto").value);
        const cantidad = Number(fila.querySelector(".det-cantidad").value);
        const costoUnitario = Number(fila.querySelector(".det-costo").value);
        if (idProducto > 0 && cantidad > 0 && costoUnitario > 0) {
          detalles.push({ idProducto, cantidad, costoUnitario });
        }
      });

      if (!detalles.length) {
        adminUI.mostrarToast("Agrega al menos un producto válido al pedido.", "error");
        return;
      }

      const payload = {
        proveedor: document.getElementById("pedProveedor").value.trim(),
        fechaPedido: document.getElementById("pedFecha").value || null,
        detalles,
      };

      btn.disabled = true;
      btn.textContent = "Creando...";
      try {
        await api.post("/pedidos", payload);
        adminUI.mostrarToast("Pedido creado en estado Pendiente.", "ok");
        adminUI.cerrarModal();
        vistaActiva = "pedidos";
        await cargarYRenderizar();
      } catch (err) {
        adminUI.mostrarToast(err.message, "error");
        btn.disabled = false;
        btn.textContent = "Crear pedido";
      }
    });
  }

  async function recibirPedido(idPedido) {
    if (!confirm(`¿Marcar el pedido #${idPedido} como RECIBIDO? Se sumará el stock al inventario.`)) return;

    try {
      await api.post(`/pedidos/${idPedido}/recibir`, {});
      adminUI.mostrarToast("Pedido recibido. Stock actualizado en inventario.", "ok");
      await cargarYRenderizar();
    } catch (err) {
      adminUI.mostrarToast(err.message, "error");
    }
  }

  async function cancelarPedido(idPedido) {
    if (!confirm(`¿Seguro que deseas CANCELAR el pedido #${idPedido}?`)) return;

    try {
      await api.post(`/pedidos/${idPedido}/cancelar`, {});
      adminUI.mostrarToast("Pedido cancelado.", "ok");
      await cargarYRenderizar();
    } catch (err) {
      adminUI.mostrarToast(err.message, "error");
    }
  }

  // ===== Eventos y carga =====
  function enlazarEventos() {
    contenedorActual.querySelectorAll("[data-tab]").forEach((btn) => {
      btn.addEventListener("click", () => {
        vistaActiva = btn.dataset.tab;
        contenedorActual.innerHTML =
          construirTabsHtml() +
          (vistaActiva === "productos" ? construirVistaProductos() : construirVistaPedidos());
        enlazarEventos();
      });
    });

    if (vistaActiva === "productos") {
      const formFiltros = contenedorActual.querySelector("#formFiltrosProductos");
      const inputBuscar = contenedorActual.querySelector("#filtroProdBuscar");
      const selectCat = contenedorActual.querySelector("#filtroProdCategoria");

      const aplicar = async (e) => {
        if (e) e.preventDefault();
        filtroProd.buscar = inputBuscar.value.trim();
        filtroProd.categoria = selectCat.value;
        await cargarYRenderizar();
      };

      formFiltros?.addEventListener("submit", aplicar);
      selectCat?.addEventListener("change", aplicar);

      contenedorActual.querySelector("#btnNuevoProducto")?.addEventListener("click", () => abrirModalProducto(null));

      contenedorActual.querySelectorAll("[data-editar-prod]").forEach((btn) => {
        btn.addEventListener("click", () => {
          const id = Number(btn.dataset.editarProd);
          const prod = productosCache.find((p) => p.idProducto === id);
          if (prod) abrirModalProducto(prod);
        });
      });

      contenedorActual.querySelectorAll("[data-eliminar-prod]").forEach((btn) => {
        btn.addEventListener("click", () => eliminarProducto(Number(btn.dataset.eliminarProd)));
      });
    } else {
      const formFiltros = contenedorActual.querySelector("#formFiltrosPedidos");
      const inputProv = contenedorActual.querySelector("#filtroPedProveedor");
      const selectEstado = contenedorActual.querySelector("#filtroPedEstado");

      const aplicar = async (e) => {
        if (e) e.preventDefault();
        filtroPed.proveedor = inputProv.value.trim();
        filtroPed.estado = selectEstado.value;
        await cargarYRenderizar();
      };

      formFiltros?.addEventListener("submit", aplicar);
      selectEstado?.addEventListener("change", aplicar);

      contenedorActual.querySelector("#btnNuevoPedido")?.addEventListener("click", abrirModalNuevoPedido);

      contenedorActual.querySelectorAll("[data-ver-pedido]").forEach((btn) => {
        btn.addEventListener("click", () => {
          const id = Number(btn.dataset.verPedido);
          const pedido = pedidosCache.find((p) => p.idPedido === id);
          if (pedido) abrirModalDetallePedido(pedido);
        });
      });

      contenedorActual.querySelectorAll("[data-recibir-pedido]").forEach((btn) => {
        btn.addEventListener("click", () => recibirPedido(Number(btn.dataset.recibirPedido)));
      });

      contenedorActual.querySelectorAll("[data-cancelar-pedido]").forEach((btn) => {
        btn.addEventListener("click", () => cancelarPedido(Number(btn.dataset.cancelarPedido)));
      });
    }
  }

  async function cargarYRenderizar() {
    const [todosProductos, productosFiltrados, pedidos] = await Promise.all([
      api.get("/productos"),
      api.get("/productos", filtroProd),
      api.get("/pedidos", filtroPed),
    ]);

    todosProductosCache = Array.isArray(todosProductos) ? todosProductos : [];
    productosCache = Array.isArray(productosFiltrados) ? productosFiltrados : [];
    pedidosCache = Array.isArray(pedidos) ? pedidos : [];

    contenedorActual.innerHTML =
      construirTabsHtml() +
      (vistaActiva === "productos" ? construirVistaProductos() : construirVistaPedidos());
    enlazarEventos();
  }

  async function renderPedidos(contenedor) {
    contenedorActual = contenedor;
    await cargarYRenderizar();
  }

  adminUI.registrarModulo("pedidos", {
    render: renderPedidos,
  });
})();