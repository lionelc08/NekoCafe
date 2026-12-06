// ============================================================
// NekoCafe.Web/admin/js/modulos/dashboard.js
// Panel principal: KPIs y alertas activas desde GET /api/alertas
// ============================================================

(function () {
  function claseSeveridad(severidad) {
    const s = String(severidad || "").toLowerCase();
    if (s.includes("alta") || s.includes("crit")) return "badge--error";
    if (s.includes("media") || s.includes("warn")) return "badge--alerta";
    if (s.includes("baja") || s.includes("info")) return "badge--ok";
    return "badge--neutro";
  }

  function moduloDestino(tipo) {
    const t = String(tipo || "").toLowerCase();
    if (t.includes("stock") || t.includes("producto") || t.includes("pedido") || t.includes("invent")) {
      return { modulo: "pedidos", texto: "Ir a Inventario y Pedidos" };
    }
    if (t.includes("reserva")) {
      return { modulo: "reservas", texto: "Ir a Reservas" };
    }
    if (t.includes("gato") || t.includes("adop")) {
      return { modulo: "gatos", texto: "Ir a Gatos" };
    }
    return null;
  }

  function construirHtml(data) {
    const total = Number(data?.total ?? 0);
    const stockBajo = Number(data?.stockBajo ?? 0);
    const reservasHoy = Number(data?.reservasHoy ?? 0);
    const pedidosDemorados = Number(data?.pedidosDemorados ?? 0);
    const gatosLargaEstadia = Number(data?.gatosLargaEstadia ?? 0);
    const items = Array.isArray(data?.items) ? data.items : [];

    const badgeTotal = total > 0
      ? `<span class="badge badge--alerta">${total} ${total === 1 ? "alerta activa" : "alertas activas"}</span>`
      : `<span class="badge badge--ok">Sin alertas pendientes</span>`;

    const tarjetas = `
      <section class="kpi-grid">
        <article class="card" data-ir-modulo="pedidos" style="cursor:pointer" title="Ver inventario">
          <div class="kpi__label">Stock bajo (&lt; 10)</div>
          <div class="kpi__valor">${stockBajo}</div>
        </article>
        <article class="card" data-ir-modulo="reservas" style="cursor:pointer" title="Ver reservas">
          <div class="kpi__label">Reservas de hoy</div>
          <div class="kpi__valor">${reservasHoy}</div>
        </article>
        <article class="card" data-ir-modulo="pedidos" style="cursor:pointer" title="Ver pedidos">
          <div class="kpi__label">Pedidos demorados (&gt; 3 días)</div>
          <div class="kpi__valor">${pedidosDemorados}</div>
        </article>
        <article class="card" data-ir-modulo="gatos" style="cursor:pointer" title="Ver gatos">
          <div class="kpi__label">Gatos larga estadía (&gt; 1 año)</div>
          <div class="kpi__valor">${gatosLargaEstadia}</div>
        </article>
      </section>
    `;

    const listaHtml = items.length
      ? `
        <div class="tabla-wrap">
          <table class="tabla">
            <thead>
              <tr>
                <th>Tipo</th>
                <th>Severidad</th>
                <th>Detalle</th>
                <th>Acción</th>
              </tr>
            </thead>
            <tbody>
              ${items.map((item) => {
                const destino = moduloDestino(item.tipo);
                return `
                  <tr>
                    <td><strong>${adminUI.escapar(item.tipo)}</strong></td>
                    <td>
                      <span class="badge ${claseSeveridad(item.severidad)}">
                        ${adminUI.escapar(item.severidad || "Media")}
                      </span>
                    </td>
                    <td>${adminUI.escapar(item.mensaje)}</td>
                    <td class="tabla__acciones">
                      ${destino
                        ? `<button type="button" class="btn btn--borde btn--xs" data-ir-modulo="${destino.modulo}">${destino.texto}</button>`
                        : `<span class="sub">—</span>`}
                    </td>
                  </tr>`;
              }).join("")}
            </tbody>
          </table>
        </div>
      `
      : `
        <div class="vacio">
          <span class="pata pata--rosa"></span>
          <h3>Todo al día en Neko Cafe</h3>
          <p>No hay alertas de stock, reservas del día, pedidos demorados ni gatos con larga estadía.</p>
        </div>
      `;

    return `
      <div class="toolbar">
        <div class="toolbar__filtros">
          ${badgeTotal}
        </div>
        <button type="button" id="btnRefrescarAlertas" class="btn btn--borde btn--sm">
          Actualizar alertas
        </button>
      </div>
      ${tarjetas}
      ${listaHtml}
    `;
  }

  async function renderDashboard(contenedor) {
    const data = await api.get("/alertas");
    contenedor.innerHTML = construirHtml(data);

    const btnRefrescar = contenedor.querySelector("#btnRefrescarAlertas");
    if (btnRefrescar) {
      btnRefrescar.addEventListener("click", async () => {
        btnRefrescar.disabled = true;
        btnRefrescar.textContent = "Actualizando...";
        try {
          await renderDashboard(contenedor);
          adminUI.mostrarToast("Alertas actualizadas.", "ok");
        } catch (err) {
          adminUI.mostrarToast(err.message, "error");
          btnRefrescar.disabled = false;
          btnRefrescar.textContent = "Actualizar alertas";
        }
      });
    }

    contenedor.querySelectorAll("[data-ir-modulo]").forEach((el) => {
      el.addEventListener("click", () => {
        adminUI.cargarModulo(el.dataset.irModulo);
      });
    });
  }

  adminUI.registrarModulo("dashboard", {
    render: renderDashboard,
  });
})();